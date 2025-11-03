using AutoMapper;
using Microsoft.EntityFrameworkCore;

namespace Haceb.InnovaHaceb.Application.Database.Solicitud.Queries.GetSoliitudById
{
    public class GetSoliitudByIdQuery : IGetSoliitudByIdQuery
    {
        private readonly IDataBaseSevice _dataBaseSevice;
        private readonly IMapper _mapper;
        public GetSoliitudByIdQuery(IDataBaseSevice dataBaseSevice, IMapper mapper)
        {
            _dataBaseSevice = dataBaseSevice;
            _mapper = mapper;
        }

        public async Task<GetSoliitudByIdModel> ExecuteAsync(int solicitudId)
        {
            var solicitudEntity = await _dataBaseSevice.Solicitudes.FirstOrDefaultAsync(x=> x.IdSolicitud == solicitudId);
            var result = _mapper.Map<GetSoliitudByIdModel>(solicitudEntity);
            return result;
        }
    }
}
