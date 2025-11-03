using Haceb.InnovaHaceb.Domain.Entities.Usuario;


namespace Haceb.InnovaHaceb.Application.Database.Solicitud.Queries.GetAllSolicitud
{
    public class GetAllSolicitudModel
    {
        public int IdSolicitud { get; set; }
        public string Titulo { get; set; } = null!;
        public string Descripcion { get; set; } = null!;
        public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
        public int IdUsuarioSolicitante { get; set; }
        public int IdEstado { get; set; }
        public UsuarioEntity Usuario { get; set; } = null!;

    }
}
