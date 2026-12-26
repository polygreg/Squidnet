using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Squidnet.Web.Infrastructure;

namespace Squidnet.Web.Data;

/// <summary>Shared queries for the administrator role.</summary>
public static class AdministratorQueries
{
    /// <summary>Gets a query for the user IDs of all administrators.</summary>
    public static IQueryable<string> AdministratorIds(this ApplicationDbContext db) =>
        from userRole in db.UserRoles
        join role in db.Roles on userRole.RoleId equals role.Id
        where role.Name == AppRoles.Administrator
        select userRole.UserId;

    /// <summary>
    /// Runs a change to a user in a transaction, and undoes it if it fails or if no administrator remains.
    /// A lock on the role row makes these changes occur one at a time, also with many app instances.
    /// </summary>
    /// <param name="db">The database context that the user manager also uses.</param>
    /// <param name="change">The change. It can run again after a temporary database error, thus it must load its own data.</param>
    /// <param name="cancellationToken">Stops the operation.</param>
    public static Task<IdentityResult> ChangeUserAndKeepAdministratorAsync(
        this ApplicationDbContext db, Func<Task<IdentityResult>> change, CancellationToken cancellationToken) =>
        db.Database.CreateExecutionStrategy().ExecuteAsync(async () =>
        {
            // Remove data from before the lock, or from an attempt that failed.
            db.ChangeTracker.Clear();
            await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);

            await db.Roles
                .FromSql($"SELECT * FROM [AspNetRoles] WITH (UPDLOCK) WHERE [Name] = {AppRoles.Administrator}")
                .AsNoTracking()
                .SingleAsync(cancellationToken);

            var result = await change();
            if (result.Succeeded && !await db.AdministratorIds().AnyAsync(cancellationToken))
            {
                result = IdentityResult.Failed(new IdentityError
                {
                    Code = "LastAdministrator",
                    Description = "This change is not possible, because there must be a minimum of one administrator."
                });
            }

            // If there is no commit, the transaction undoes all changes when it closes.
            if (result.Succeeded)
            {
                await transaction.CommitAsync(cancellationToken);
            }

            return result;
        });
}
