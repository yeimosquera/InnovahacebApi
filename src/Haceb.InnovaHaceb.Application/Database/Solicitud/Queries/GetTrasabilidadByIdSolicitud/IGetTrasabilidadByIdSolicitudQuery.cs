

namespace Haceb.InnovaHaceb.Application.Database.Solicitud.Queries.GetTrasabilidadByIdSolicitud
{
    public interface IGetTrasabilidadByIdSolicitudQuery
    {
        Task<List<GetTrasabilidadByIdSolicitudModel>> ExecuteAsync(int idSolicitud);
    }
}
