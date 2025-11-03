using Haceb.InnovaHaceb.Domain.Entities.Rol;
using Haceb.InnovaHaceb.Domain.Entities.Solicitud;
using Haceb.InnovaHaceb.Domain.Entities.Usuario;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Storage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Haceb.InnovaHaceb.Application.Database
{
    public interface IDataBaseSevice
    {
        DbSet<RolEntity> Roles { get; set; }
        DbSet<UsuarioEntity> Usuarios { get; set; }
        DbSet<SolicitudEntity> Solicitudes { get; set; }
        DbSet<HistorialSolicitudEntity> HistorialSolicitudes { get; set; }
        DatabaseFacade Database { get; }
        Task<bool> SaveAsync();
    }
}
