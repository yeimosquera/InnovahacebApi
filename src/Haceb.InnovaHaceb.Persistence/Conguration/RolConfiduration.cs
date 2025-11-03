using Haceb.InnovaHaceb.Domain.Entities.Rol;
using Haceb.InnovaHaceb.Domain.Entities.Solicitud;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Haceb.InnovaHaceb.Persistence.Conguration
{
    public class RolConfiguration
    {
        public RolConfiguration(EntityTypeBuilder<RolEntity> entityBuilder)
        {
            entityBuilder.HasKey(x => x.IdRol);
            entityBuilder.Property(x => x.Nombre).IsRequired();
            entityBuilder.Property(x => x.Descripcion);          

        }
    }
}
