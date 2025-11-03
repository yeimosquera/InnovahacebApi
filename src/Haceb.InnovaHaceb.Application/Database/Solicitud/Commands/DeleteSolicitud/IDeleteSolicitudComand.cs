

namespace Haceb.InnovaHaceb.Application.Database.Solicitud.Commands.DeleteSolicitud
{
    public interface IDeleteSolicitudComand
    {
        Task<bool> ExecuteAsync(int solicitudId);
    }
}
