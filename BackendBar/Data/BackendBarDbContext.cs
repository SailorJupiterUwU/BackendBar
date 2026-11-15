using BackendBar.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace BackendBar.Data
{
    public class BackendBarDbContext : IdentityDbContext<ApplicationUser>
    {
        public BackendBarDbContext(DbContextOptions <BackendBarDbContext> options) : base(options)
        {


        }

        public DbSet<Proveedor> Proveedores => Set<Proveedor>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Proveedor>(entity =>
            {
                entity.Property(p => p.Nombre).HasMaxLength(100);
                entity.Property(p => p.Telefono).HasMaxLength(20);
            });
        }

    }
}
