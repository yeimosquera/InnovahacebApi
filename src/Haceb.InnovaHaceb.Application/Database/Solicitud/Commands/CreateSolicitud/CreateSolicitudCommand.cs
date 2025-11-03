using AutoMapper;
using Haceb.InnovaHaceb.Domain.Entities.Solicitud;


namespace Haceb.InnovaHaceb.Application.Database.Solicitud.Commands.CreateSolicitud
{
    public class CreateSolicitudCommand: ICreateSolicitudCommand
    {
        private readonly IDataBaseSevice _dataBaseSevice;
        private readonly IMapper _mapper;
        public CreateSolicitudCommand(IDataBaseSevice dataBaseSevice, IMapper mapper)
        {
            _dataBaseSevice = dataBaseSevice;
            _mapper = mapper;
        }

        public async Task<CreateSolicitudModel> ExecuteAsync(CreateSolicitudModel model)
        {
            try
            {

           
            var solicitudEntity = _mapper.Map<SolicitudEntity>(model);
            await _dataBaseSevice.Solicitudes.AddAsync(solicitudEntity);
            var result = await _dataBaseSevice.SaveAsync();
            
            return model;
            }
            catch (Exception ex)
            {

                throw;
            }
        }
    }
}
