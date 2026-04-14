using Microsoft.EntityFrameworkCore;
using TcgStore.Api.Entities;

namespace TcgStore.Api.Data
{
    public class ApplicationDbContext : DbContext
    {
        // El constructor recibe la conexión y se la pasa a la clase base
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        // Estas propiedades "DbSet" son las que se convertirán en tablas en SQL Server
        public DbSet<TcgGame> TcgGames { get; set; }
        public DbSet<CardSet> CardSets { get; set; }
        public DbSet<CardCatalog> CardCatalogs { get; set; }
        public DbSet<Inventory> Inventories { get; set; }

        // Opcional: Aquí podemos forzar reglas extra al crear las tablas
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Por ejemplo, le decimos a SQL que la columna Metadata de CardCatalog 
            // no es un texto cualquiera, sino un JSON. (Disponible en EF Core 8+)
            // modelBuilder.Entity<CardCatalog>().OwnsOne(c => c.Metadata, builder => { builder.ToJson(); });
        }
    }
}