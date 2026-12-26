using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Squidnet.Web.Infrastructure;

namespace Squidnet.Web.Data;

/// <summary>Prepares the database when the app starts.</summary>
public static partial class DatabaseInitialiser
{
    /// <summary>
    /// Applies the migrations (Development only) and creates the first administrator.
    /// In Azure, the deployment workflow applies the migrations before the app starts.
    /// </summary>
    public static async Task InitialiseDatabaseAsync(this WebApplication app)
    {
        await using var scope = app.Services.CreateAsyncScope();

        if (app.Environment.IsDevelopment())
        {
            await scope.ServiceProvider.GetRequiredService<ApplicationDbContext>().Database.MigrateAsync();
        }

        await SeedAdministratorAsync(scope.ServiceProvider, app.Configuration, app.Logger);
    }

    /// <summary>
    /// Creates the first administrator from the settings SeedAdmin:Email and SeedAdmin:Password.
    /// It does nothing if the settings are empty or if an administrator exists.
    /// </summary>
    private static async Task SeedAdministratorAsync(IServiceProvider services, IConfiguration configuration, ILogger logger)
    {
        var email = configuration["SeedAdmin:Email"];
        var password = configuration["SeedAdmin:Password"];
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            return;
        }

        var userManager = services.GetRequiredService<UserManager<IdentityUser>>();
        if ((await userManager.GetUsersInRoleAsync(AppRoles.Administrator)).Count > 0)
        {
            return;
        }

        var user = new IdentityUser { UserName = email, Email = email, EmailConfirmed = true };
        var result = await userManager.CreateAsync(user, password);
        if (result.Succeeded)
        {
            result = await userManager.AddToRoleAsync(user, AppRoles.Administrator);
        }

        if (result.Succeeded)
        {
            LogAdministratorCreated(logger);
        }
        else
        {
            LogAdministratorFailed(logger, string.Join(" ", result.Errors.Select(e => e.Description)));
        }
    }

    [LoggerMessage(LogLevel.Information, "The first administrator was created.")]
    private static partial void LogAdministratorCreated(ILogger logger);

    [LoggerMessage(LogLevel.Error, "The first administrator was not created: {Errors}")]
    private static partial void LogAdministratorFailed(ILogger logger, string errors);
}
