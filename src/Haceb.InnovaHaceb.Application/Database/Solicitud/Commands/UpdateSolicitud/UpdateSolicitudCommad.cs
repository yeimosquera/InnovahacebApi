using AutoMapper;
using Haceb.InnovaHaceb.Domain.Entities.Solicitud;
using Microsoft.AspNetCore.Mvc;


namespace Haceb.InnovaHaceb.Application.Database.Solicitud.Commands.UpdateSolicitud
{
    public class UpdateSolicitudCommad: IUpdateSolicitudCommad
    {
        private readonly IDataBaseSevice _dataBaseSevice;
        private readonly IMapper _mapper;
        public UpdateSolicitudCommad(IDataBaseSevice dataBaseSevice, IMapper mapper)
        {
            _dataBaseSevice = dataBaseSevice;
            _mapper = mapper;
        }

        public async Task<UpdateSolicitudModel> ExecuteAsync(UpdateSolicitudModel model)
        {
            
           var solicitudEntity = _mapper.Map<SolicitudEntity>(model);
            _dataBaseSevice.Solicitudes.Update(solicitudEntity);
            await _dataBaseSevice.SaveAsync();
            return model;
            
        }
    }

}
