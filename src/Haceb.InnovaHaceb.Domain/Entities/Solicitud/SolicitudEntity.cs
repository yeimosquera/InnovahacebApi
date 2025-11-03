using Haceb.InnovaHaceb.Domain.Entities.Usuario;


namespace Haceb.InnovaHaceb.Domain.Entities.Solicitud
{
    public class SolicitudEntity
    {
        public int IdSolicitud { get; set; }
        public string Titulo { get; set; } = null!;
        public string Descripcion { get; set; } = null!;
        public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
        public int IdUsuarioSolicitante { get; set; }
        public UsuarioEntity Usuario { get; set; } = null!;
        //public int IdEstado { get; set; } = 1;


    }
}
