
namespace Haceb.InnovaHaceb.Application.Database.Solicitud.Commands.CreateSolicitud
{
    public class CreateSolicitudModel
    {
        public string Titulo { get; set; } = null!;
        public string Descripcion { get; set; } = null!;
        public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
        public int IdUsuarioSolicitante { get; set; }
        public int IdEstado { get; set; } 
    }
}
