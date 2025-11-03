

namespace Haceb.InnovaHaceb.Application.Database.Solicitud.Commands.CreateSolicitud
{
    public interface ICreateSolicitudCommand
    {
        Task<CreateSolicitudModel> ExecuteAsync(CreateSolicitudModel model);
    }
}
