using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using SaruFin.Domain.Entities;
using SaruFin.Domain.ValueObjects;
using SaruFin.Infrastructure.Identity;

namespace SaruFin.Infrastructure.Persistence;

public class AppDbContext(DbContextOptions<AppDbContext> options)
    : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>(options)
{
    public DbSet<Wallet> Wallets => Set<Wallet>();
    public DbSet<Asset> Assets => Set<Asset>();
    public DbSet<FixedIncomeProduct> FixedIncomeProducts => Set<FixedIncomeProduct>();

    protected override void ConfigureConventions(ModelConfigurationBuilder config)
    {
        config.Properties<Money>().HaveConversion<MoneyConverter>();
        config.Properties<DateTime>().HaveConversion<UtcConverter>();
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Asset>().HasIndex(a => a.Ticker).IsUnique();
        builder.Entity<FixedIncomeProduct>();

        builder.Entity<Wallet>(wallet =>
        {
            wallet.HasIndex(w => w.UserId).IsUnique();
            wallet.HasOne<ApplicationUser>().WithOne().HasForeignKey<Wallet>(w => w.UserId);
            wallet.Property(w => w.Balance).IsConcurrencyToken();

            wallet.HasMany(w => w.Entries).WithOne().HasForeignKey("WalletId").IsRequired();
            wallet.HasMany(w => w.Trades).WithOne().HasForeignKey("WalletId").IsRequired();
            wallet.HasMany(w => w.Investments).WithOne().HasForeignKey("WalletId").IsRequired();
        });

        builder.Entity<Trade>().HasOne<Asset>().WithMany().HasForeignKey(t => t.AssetId);
        builder.Entity<FixedIncomeInvestment>() .HasOne<FixedIncomeProduct>().WithMany().HasForeignKey(i => i.ProductId);
        
        foreach (var type in builder.Model.GetEntityTypes() .Where(t => typeof(Entity).IsAssignableFrom(t.ClrType)))
            
            builder.Entity(type.ClrType).Property(nameof(Entity.Id)).ValueGeneratedNever();
    }
}

public class MoneyConverter() : ValueConverter<Money, long>(money => (long)(money.Amount * 100), cents => new Money(cents / 100m));

public class UtcConverter() : ValueConverter<DateTime, DateTime>(value => value, value => DateTime.SpecifyKind(value, DateTimeKind.Utc));