

namespace Haceb.InnovaHaceb.Application.Database.Solicitud.Queries.GetTrasabilidadByIdSolicitud
{
    public class GetTrasabilidadByIdSolicitudModel
    {
        public string Usuario { get; set; } = string.Empty;
        public string EstadoAnterior { get; set; } = string.Empty;
        public string EstadoNuevo { get; set; } = string.Empty;
        public string Comentario { get; set; } = string.Empty;
        public DateTime FechaCreacion { get; set; }
    }
}
