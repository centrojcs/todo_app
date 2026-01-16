using Microsoft.EntityFrameworkCore;
using TodoApp.DTO.shared;

namespace TodoApp.Infrastructure.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<tbl_Actividades> tbl_Actividades { get; set; }
        public DbSet<tbl_Tareas> tbl_Tareas { get; set; }
        public DbSet<tbl_TipoEstado> tbl_TiposEstado { get; set; }
        public DbSet<tbl_HistorialCambios> tbl_HistorialCambios { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<tbl_TipoEstado>().HasData(
                new tbl_TipoEstado { fld_id = 1, fld_nombre = "Pendiente" },
                new tbl_TipoEstado { fld_id = 2, fld_nombre = "En Progreso" },
                new tbl_TipoEstado { fld_id = 3, fld_nombre = "Completada" },
                new tbl_TipoEstado { fld_id = 4, fld_nombre = "Cancelada" }
            );

        }
    }
}