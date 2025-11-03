using AutoMapper;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Haceb.InnovaHaceb.Application.Database.Solicitud.Queries.GetTrasabilidadByIdSolicitud
{
    public class GetTrasabilidadByIdSolicitudQuery: IGetTrasabilidadByIdSolicitudQuery
    {
        private readonly IDataBaseSevice _dataBaseSevice;
        private readonly IMapper _mapper;
        public GetTrasabilidadByIdSolicitudQuery(IDataBaseSevice dataBaseSevice, IMapper mapper)
        {
            _dataBaseSevice = dataBaseSevice;
            _mapper = mapper;
        }

        public async Task<List<GetTrasabilidadByIdSolicitudModel>> ExecuteAsync(int idSolicitud)
        {
            try 
            {
                
            var trasabilidad = await _dataBaseSevice.Database
                .SqlQueryRaw<GetTrasabilidadByIdSolicitudModel>(
                    "EXEC [dbo].[getHistorilaActividades] @IdSolicitud={0}", idSolicitud)
                .ToListAsync();

            return trasabilidad;

            }
            catch (Exception ex)
            {
                throw;
            }
        }



    }
}
