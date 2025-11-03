

using Microsoft.EntityFrameworkCore;

namespace Haceb.InnovaHaceb.Application.Database.Solicitud.Commands.DeleteSolicitud
{
    public class DeleteSolicitudComand: IDeleteSolicitudComand
    {
        private readonly IDataBaseSevice _dataBaseSevice;
        public DeleteSolicitudComand(IDataBaseSevice dataBaseSevice)
        {
            _dataBaseSevice = dataBaseSevice;           
        }

        public async Task<bool> ExecuteAsync(int solicitudId)
        {
            var solicitudEntity = await _dataBaseSevice.Solicitudes.FirstOrDefaultAsync(x => x.IdSolicitud == solicitudId);

            if (solicitudEntity == null)
                return false;


            _dataBaseSevice.Solicitudes.Remove(solicitudEntity);
            await _dataBaseSevice.SaveAsync();
            return true;
        }
    }


}
