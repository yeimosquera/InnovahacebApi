using AutoMapper;
using Microsoft.EntityFrameworkCore;


namespace Haceb.InnovaHaceb.Application.Database.Solicitud.Queries.GetAllSolicitud
{
    public class GetAllSolicitudQuery: IGetAllSolicitudQuery
    {
        private readonly IDataBaseSevice _dataBaseSevice;
        private readonly IMapper _mapper;
        public GetAllSolicitudQuery(IDataBaseSevice dataBaseSevice, IMapper mapper)
        {
            _dataBaseSevice = dataBaseSevice;
            _mapper = mapper;
        }

        public async Task<List<GetAllSolicitudModel>> ExecuteAsync()
        {
            var solicitudEntities = await _dataBaseSevice.Solicitudes
                   .FromSqlRaw("EXEC [dbo].[Usp_GetAllSolicitudes]")
                   .ToListAsync();

            var result = _mapper.Map<List<GetAllSolicitudModel>>(solicitudEntities);
            return result;
        }
    }
}
