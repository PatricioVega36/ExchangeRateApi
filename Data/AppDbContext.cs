using Microsoft.EntityFrameworkCore;
using ExchangeRateAPI.Models;

namespace ExchangeRateAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Currency> Currencies { get; set; }
        public DbSet<ExchangeRate> ExchangeRates { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configurar tabla Currency
            modelBuilder.Entity<Currency>(entity =>
            {
                entity.HasKey(c => c.Id);
                entity.Property(c => c.Symbol).IsRequired().HasMaxLength(10).IsUnicode(false);
                entity.Property(c => c.Name).IsRequired().HasMaxLength(100);
                entity.HasIndex(c => c.Symbol).IsUnique();
            });

            // Configurar tabla ExchangeRate
            modelBuilder.Entity<ExchangeRate>(entity =>
            {
                entity.HasKey(er => er.Id);
                entity.Property(er => er.Rate).HasColumnType("decimal(18,6)").IsRequired();
                entity.Property(er => er.Date).IsRequired();
                entity.Property(er => er.BaseCurrency).IsRequired().HasMaxLength(10).IsUnicode(false);
                entity.Property(er => er.TargetCurrency).IsRequired().HasMaxLength(10).IsUnicode(false);

                // Configurar relaciones con RESTRICT para evitar ciclos de cascada
                entity.HasOne(er => er.BaseCurrencyNavigation)
                    .WithMany(c => c.BaseRates)
                    .HasForeignKey(er => er.BaseCurrency)
                    .HasPrincipalKey(c => c.Symbol)
                    .OnDelete(DeleteBehavior.Restrict); // ⚠️ IMPORTANTE: Restrict, no Cascade

                entity.HasOne(er => er.TargetCurrencyNavigation)
                    .WithMany(c => c.TargetRates)
                    .HasForeignKey(er => er.TargetCurrency)
                    .HasPrincipalKey(c => c.Symbol)
                    .OnDelete(DeleteBehavior.Restrict); // ⚠️ IMPORTANTE: Restrict, no Cascade

                // Índice compuesto para mejorar rendimiento
                entity.HasIndex(er => new { er.BaseCurrency, er.TargetCurrency, er.Date });
            });

            // Seed data inicial - Monedas comunes
            modelBuilder.Entity<Currency>().HasData(
                new Currency { Id = 1, Symbol = "EUR", Name = "Euro" },
                new Currency { Id = 2, Symbol = "USD", Name = "US Dollar" },
                new Currency { Id = 3, Symbol = "GBP", Name = "British Pound" },
                new Currency { Id = 4, Symbol = "JPY", Name = "Japanese Yen" },
                new Currency { Id = 5, Symbol = "CHF", Name = "Swiss Franc" },
                new Currency { Id = 6, Symbol = "CAD", Name = "Canadian Dollar" },
                new Currency { Id = 7, Symbol = "AUD", Name = "Australian Dollar" },
                new Currency { Id = 8, Symbol = "CNY", Name = "Chinese Yuan" }
            );
        }
    }
}