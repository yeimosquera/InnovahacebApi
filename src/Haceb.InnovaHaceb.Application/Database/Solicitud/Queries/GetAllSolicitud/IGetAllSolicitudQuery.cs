
namespace Haceb.InnovaHaceb.Application.Database.Solicitud.Queries.GetAllSolicitud
{
    public interface IGetAllSolicitudQuery
    {
        Task<List<GetAllSolicitudModel>> ExecuteAsync();
    }
}
