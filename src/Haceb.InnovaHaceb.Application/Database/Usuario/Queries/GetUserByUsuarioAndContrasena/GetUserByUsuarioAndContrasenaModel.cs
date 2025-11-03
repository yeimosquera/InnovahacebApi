using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Haceb.InnovaHaceb.Application.Database.Usuario.Queries.GetUserByUsurioAndContrasena
{
    public class GetUserByUsuarioAndContrasenaModel
    {
        public int IdUsuario { get; set; }
        public string Nombre { get; set; } = null!;
        public string PrimerApellido { get; set; } = null!;
        public string SegundoApellido { get; set; } = null!;
        public string Correo { get; set; } = null!;
        public string Token { get; set; }
    }
}
