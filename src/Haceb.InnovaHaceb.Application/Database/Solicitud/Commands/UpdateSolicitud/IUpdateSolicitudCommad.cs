

namespace Haceb.InnovaHaceb.Application.Database.Solicitud.Commands.UpdateSolicitud
{
    public interface IUpdateSolicitudCommad
    {
        Task<UpdateSolicitudModel> ExecuteAsync(UpdateSolicitudModel model);
    }
}
