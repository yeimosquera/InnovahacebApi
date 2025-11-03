

namespace Haceb.InnovaHaceb.Domain.Entities.Solicitud
{
    public class HistorialSolicitudEntity
    {
        public int IdHistorial { get; set; }
        public int IdSolicitud { get; set; }
        public int IdUsuario { get; set; }
        public int IdEstadoAnterior { get; set; }
        public int IdEstadoNuevo { get; set; }
        public string Comentario { get; set; } = null!;
        public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
    }
}
