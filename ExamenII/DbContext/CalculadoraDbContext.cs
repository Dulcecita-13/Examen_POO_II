using ExamenII.Entities;
using Microsoft.EntityFrameworkCore;

namespace ExamenII.DbContext
{
    public class CalculadoraDbContext : Microsoft.EntityFrameworkCore.DbContext
    {
        public CalculadoraDbContext(DbContextOptions<CalculadoraDbContext> options) : base(options)
        {
        }

        public DbSet<OperationEntity> Operaciones { get; set; } = null!;
        public DbSet<PasoEntity> Pasos { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<OperationEntity>()
                .HasMany(o => o.Pasos)
                .WithOne(p => p.Operation)
                .HasForeignKey(p => p.OperationEntityId)
                .OnDelete(DeleteBehavior.Cascade);
        }

        




    }
}