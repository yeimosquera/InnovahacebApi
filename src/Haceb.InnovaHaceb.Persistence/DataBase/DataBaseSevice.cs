using Haceb.InnovaHaceb.Application.Database;
using Haceb.InnovaHaceb.Domain.Entities.Rol;
using Haceb.InnovaHaceb.Domain.Entities.Solicitud;
using Haceb.InnovaHaceb.Domain.Entities.Usuario;
using Haceb.InnovaHaceb.Persistence.Conguration;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;


namespace Haceb.InnovaHaceb.Persistence.DataBase
{
    public class DataBaseSevice: DbContext, IDataBaseSevice
    {
        public DataBaseSevice(DbContextOptions<DataBaseSevice> options) : base(options)
        {

        }
        public DbSet<RolEntity> Roles { get; set; } 
        public DbSet<UsuarioEntity> Usuarios { get; set; } 
        public DbSet<SolicitudEntity> Solicitudes { get; set; } 
        public DbSet<HistorialSolicitudEntity> HistorialSolicitudes { get; set; }
        public DatabaseFacade Database => base.Database;

        public async Task<bool> SaveAsync()
        {
            return await SaveChangesAsync() > 0;
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            EntityConfiguration(modelBuilder);
        }

        private void EntityConfiguration(ModelBuilder modelBuilder)
        {
            new UsuarioCofiguration(modelBuilder.Entity<UsuarioEntity>().ToTable("Usuario"));
            new SolicitudConfiguration(modelBuilder.Entity<SolicitudEntity>().ToTable("Solicitud"));
            new RolConfiguration(modelBuilder.Entity<RolEntity>().ToTable("Rol"));
            new HistorialSolicitudConfiguration(modelBuilder.Entity<HistorialSolicitudEntity>().ToTable("HistorialSolicitud"));
        }

    }
}
