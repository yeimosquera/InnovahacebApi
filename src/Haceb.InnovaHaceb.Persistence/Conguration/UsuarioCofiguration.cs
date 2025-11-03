using Haceb.InnovaHaceb.Domain.Entities.Usuario;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Haceb.InnovaHaceb.Persistence.Conguration
{
    public class UsuarioCofiguration
    {
        public UsuarioCofiguration(EntityTypeBuilder<UsuarioEntity> entityBuilder)
        {
            entityBuilder.HasKey(x => x.IdUsuario);
            entityBuilder.Property(x => x.Nombre).IsRequired();
            entityBuilder.Property(x => x.PrimerApellido).IsRequired();
            entityBuilder.Property(x => x.SegundoApellido);
            entityBuilder.Property(x => x.Correo).IsRequired();
            entityBuilder.Property(x => x.Contrasena).IsRequired();

            entityBuilder.HasMany(x => x.Solicitudes)
                         .WithOne(x => x.Usuario)
                         .HasForeignKey(x => x.IdUsuarioSolicitante);
        }
    }
}
