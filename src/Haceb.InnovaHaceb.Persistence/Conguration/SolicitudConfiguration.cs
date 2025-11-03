using Haceb.InnovaHaceb.Domain.Entities.Solicitud;
using Haceb.InnovaHaceb.Domain.Entities.Usuario;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Haceb.InnovaHaceb.Persistence.Conguration
{
    public class SolicitudConfiguration
    {
        public SolicitudConfiguration(EntityTypeBuilder<SolicitudEntity> entityBuilder)
        {
            entityBuilder.HasKey(x => x.IdSolicitud);
            entityBuilder.Property(x => x.Titulo).IsRequired();
            entityBuilder.Property(x => x.Descripcion);
            entityBuilder.Property(x => x.FechaCreacion).IsRequired();
            entityBuilder.Property(x => x.IdUsuarioSolicitante).IsRequired();
            //entityBuilder.HasKey(x => x.IdEstado);

            entityBuilder.HasOne(x => x.Usuario)
                         .WithMany(x => x.Solicitudes)
                         .HasForeignKey(x => x.IdUsuarioSolicitante);
        }
    }
}
