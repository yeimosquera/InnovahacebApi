using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Haceb.InnovaHaceb.Application.Database.Usuario.Queries.GetUserByUsuarioAndContrasena
{
    public class UsuarioLoginRequest
    {
        public string Correo { get; set; } = null!;
        public string Contrasena { get; set; } = null!;
    }
}
