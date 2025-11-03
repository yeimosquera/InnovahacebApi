using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Haceb.InnovaHaceb.Application.Database.Solicitud.Commands.CreateHistorial
{
    public interface ICreateHistorialCommand
    {
        Task<CreateHistorialModel> ExecuteAsync(CreateHistorialModel model);
    }
}
