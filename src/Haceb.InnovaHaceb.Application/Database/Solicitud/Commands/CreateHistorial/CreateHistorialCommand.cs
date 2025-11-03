

using AutoMapper;
using Haceb.InnovaHaceb.Domain.Entities.Solicitud;

namespace Haceb.InnovaHaceb.Application.Database.Solicitud.Commands.CreateHistorial
{
    public class CreateHistorialCommand: ICreateHistorialCommand
    {
        private readonly IDataBaseSevice _dataBaseSevice;
        private readonly IMapper _mapper;
        public CreateHistorialCommand(IDataBaseSevice dataBaseSevice, IMapper mapper)
        {
            _dataBaseSevice = dataBaseSevice;
            _mapper = mapper;
        }

        public async Task<CreateHistorialModel> ExecuteAsync(CreateHistorialModel model)
        {
            var historialEntity = _mapper.Map<HistorialSolicitudEntity>(model);
            await _dataBaseSevice.HistorialSolicitudes.AddAsync(historialEntity);
            var result = await _dataBaseSevice.SaveAsync();
            return model;
        }
    }
}
