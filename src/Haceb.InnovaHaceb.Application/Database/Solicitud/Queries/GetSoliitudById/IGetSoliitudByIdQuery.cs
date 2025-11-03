
namespace Haceb.InnovaHaceb.Application.Database.Solicitud.Queries.GetSoliitudById
{
    public interface IGetSoliitudByIdQuery
    {
        Task<GetSoliitudByIdModel> ExecuteAsync(int solicitudId);
    }
}
