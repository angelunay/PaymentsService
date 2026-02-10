using Microsoft.EntityFrameworkCore;
using Payments.Api.Models;

namespace Payments.Api.Infrastructure
{
    public class PaymentsDbContext : DbContext
    {
        public PaymentsDbContext(DbContextOptions<PaymentsDbContext> options)
            : base(options)
        {
        }

        public DbSet<Payment> Payments => Set<Payment>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Payment>()
                .HasIndex(p => p.ReferenceId)
                .IsUnique();

            modelBuilder.Entity<Payment>()
                .Property(p => p.Status)
                .HasConversion<int>();
        }
    }
}
