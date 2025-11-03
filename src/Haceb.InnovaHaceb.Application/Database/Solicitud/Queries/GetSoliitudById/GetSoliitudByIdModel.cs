using Haceb.InnovaHaceb.Domain.Entities.Usuario;


namespace Haceb.InnovaHaceb.Application.Database.Solicitud.Queries.GetSoliitudById
{
    public class GetSoliitudByIdModel
    {
        public int IdSolicitud { get; set; }
        public string Titulo { get; set; } = null!;
        public string Descripcion { get; set; } = null!;
        public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
        public int IdUsuarioSolicitante { get; set; }
        public UsuarioEntity Usuario { get; set; } = null!;
        public int IdEstado { get; set; }
    }
}
