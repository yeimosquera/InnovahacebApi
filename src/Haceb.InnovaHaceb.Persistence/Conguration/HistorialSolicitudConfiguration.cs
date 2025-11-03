

using Haceb.InnovaHaceb.Domain.Entities.Solicitud;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Haceb.InnovaHaceb.Persistence.Conguration
{
    public class HistorialSolicitudConfiguration
    {
        public HistorialSolicitudConfiguration(EntityTypeBuilder<HistorialSolicitudEntity> entityBuilder)
        {
            entityBuilder.HasKey(x => x.IdHistorial);
            entityBuilder.Property(x => x.IdSolicitud).IsRequired();
            entityBuilder.Property(x => x.IdEstadoAnterior).IsRequired();
            entityBuilder.Property(x => x.IdEstadoNuevo).IsRequired();
            entityBuilder.Property(x => x.FechaCreacion).IsRequired();
            entityBuilder.Property(x => x.IdUsuario).IsRequired();
            entityBuilder.Property(x => x.Comentario);
        }
    }
}
