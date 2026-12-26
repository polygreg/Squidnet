using Microsoft.AspNetCore.DataProtection.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Squidnet.Web.Infrastructure;
using Squidnet.Web.Models;

namespace Squidnet.Web.Data;

/// <summary>The single database for the roster, ASP.NET Core Identity and the Data Protection keys.</summary>
public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    : IdentityDbContext(options), IDataProtectionKeyContext
{
    public DbSet<PersonnelRecord> Personnel => Set<PersonnelRecord>();
    public DbSet<Rank> Ranks => Set<Rank>();
    public DbSet<ProfilePhoto> ProfilePhotos => Set<ProfilePhoto>();
    public DbSet<AdditionalPhoto> AdditionalPhotos => Set<AdditionalPhoto>();
    public DbSet<DataProtectionKey> DataProtectionKeys => Set<DataProtectionKey>();

    /// <inheritdoc />
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Rank>(rank =>
        {
            rank.HasIndex(r => r.Name).IsUnique();
            rank.HasData(RankSeed.All);
        });

        builder.Entity<PersonnelRecord>(record =>
        {
            record.HasIndex(r => new { r.LastName, r.FirstName });
            record.HasOne(r => r.Rank).WithMany().OnDelete(DeleteBehavior.Restrict);
            record.HasOne(r => r.ProfilePhoto).WithOne().HasForeignKey<ProfilePhoto>(p => p.PersonnelRecordId);
            record.HasMany(r => r.AdditionalPhotos).WithOne().HasForeignKey(p => p.PersonnelRecordId);
        });

        // The fixed values keep the migrations stable.
        builder.Entity<IdentityRole>().HasData(new IdentityRole
        {
            Id = "5f0c7a0e-4c0b-4f0f-9d53-0f6a3a1f6b01",
            Name = AppRoles.Administrator,
            NormalizedName = AppRoles.Administrator.ToUpperInvariant(),
            ConcurrencyStamp = "a2b7c1de-83a4-4e0c-8a0d-6f0e2f9f1c02"
        });
    }

    /// <summary>Sets the audit dates, then saves the changes.</summary>
    public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
    {
        SetAuditDates();
        return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
    }

    /// <summary>Sets the audit dates, then saves the changes.</summary>
    public override int SaveChanges(bool acceptAllChangesOnSuccess)
    {
        SetAuditDates();
        return base.SaveChanges(acceptAllChangesOnSuccess);
    }

    /// <summary>Sets the created and modified dates on new and changed entities.</summary>
    private void SetAuditDates()
    {
        var now = DateTime.UtcNow;

        foreach (var entry in ChangeTracker.Entries<PersonnelRecord>())
        {
            if (entry.State == EntityState.Added)
            {
                entry.Entity.CreatedUtc = now;
            }

            if (entry.State is EntityState.Added or EntityState.Modified)
            {
                entry.Entity.ModifiedUtc = now;
            }
        }

        foreach (var entry in ChangeTracker.Entries<PhotoBase>().Where(e => e.State == EntityState.Added))
        {
            entry.Entity.CreatedUtc = now;
        }
    }
}
