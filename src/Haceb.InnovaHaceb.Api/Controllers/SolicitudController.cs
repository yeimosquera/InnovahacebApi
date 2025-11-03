using FluentValidation;
using Haceb.InnovaHaceb.Application.Database.Solicitud.Commands.CreateHistorial;
using Haceb.InnovaHaceb.Application.Database.Solicitud.Commands.CreateSolicitud;
using Haceb.InnovaHaceb.Application.Database.Solicitud.Commands.DeleteSolicitud;
using Haceb.InnovaHaceb.Application.Database.Solicitud.Commands.UpdateSolicitud;
using Haceb.InnovaHaceb.Application.Database.Solicitud.Queries.GetAllSolicitud;
using Haceb.InnovaHaceb.Application.Database.Solicitud.Queries.GetSoliitudById;
using Haceb.InnovaHaceb.Application.Database.Solicitud.Queries.GetTrasabilidadByIdSolicitud;
using Haceb.InnovaHaceb.Application.Exceptions;
using Haceb.InnovaHaceb.Application.Features;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;


namespace Haceb.InnovaHaceb.Api.Controllers
{
    [Authorize]
    [Route("api/v1/Solicitud")]
    [ApiController]
    [TypeFilter(typeof(ExceptionManager))]
    public class SolicitudController : ControllerBase
    {

        [HttpPost("create-solicitud")]
        public async Task<IActionResult> CreteSolicitud(
            [FromBody] CreateSolicitudModel model,
            [FromServices] ICreateSolicitudCommand createSolicitudCommand,
            [FromServices] IValidator<CreateSolicitudModel> validator
            )
        {
            var validationResult = await validator.ValidateAsync(model);
            if (!validationResult.IsValid)
            {
                return StatusCode(StatusCodes.Status400BadRequest,
                    ResponseApiServices.Response(StatusCodes.Status400BadRequest, validationResult.Errors)
                    );
            }

            var data = await createSolicitudCommand.ExecuteAsync(model);
            return StatusCode(StatusCodes.Status201Created,
                ResponseApiServices.Response(StatusCodes.Status201Created, data)
                );
        }

        [HttpPut("update-solicitud")]
        public async Task<IActionResult> UpdateSolicitud(
            [FromBody] UpdateSolicitudModel model,
            [FromServices] IUpdateSolicitudCommad updatesolicitud,
            [FromServices] IValidator<UpdateSolicitudModel> validator
            )
        {
            var validationResult = await validator.ValidateAsync(model);
            if (!validationResult.IsValid)
            {
                return StatusCode(StatusCodes.Status400BadRequest,
                    ResponseApiServices.Response(StatusCodes.Status400BadRequest, validationResult.Errors)
                    );
            }

            var data = await updatesolicitud.ExecuteAsync(model);
            return StatusCode(StatusCodes.Status200OK,
                ResponseApiServices.Response(StatusCodes.Status200OK, data)
                );
        }

        [HttpDelete("delete-solicitud/{idsolicitud}")]
        public async Task<IActionResult> EliminarSolicitud(int idsolicitud, [FromServices] IDeleteSolicitudComand deletesolicitud)
        {
            if (idsolicitud == 0)
            {
                return StatusCode(StatusCodes.Status400BadRequest, ResponseApiServices.Response(StatusCodes.Status400BadRequest));
            }

            var data = await deletesolicitud.ExecuteAsync(idsolicitud);
            if (!data)
            {
                return StatusCode(StatusCodes.Status404NotFound,
                ResponseApiServices.Response(StatusCodes.Status404NotFound, data)
                );
            }

            return StatusCode(StatusCodes.Status200OK, ResponseApiServices.Response(StatusCodes.Status200OK, data));
        }

        [HttpGet("list-solicitud")]
        public async Task<IActionResult> GetSolicitud([FromServices] IGetAllSolicitudQuery getsolicitudes)
        {
            var data = await getsolicitudes.ExecuteAsync();
            if (data == null || data.Count == 0)
            {
                return StatusCode(StatusCodes.Status404NotFound,
                 ResponseApiServices.Response(StatusCodes.Status404NotFound, data)
                 );
            }

            return StatusCode(StatusCodes.Status200OK, ResponseApiServices.Response(StatusCodes.Status200OK, data));


        }

        [HttpGet("get-solicitudById/{idsolicitud}")]
        public async Task<IActionResult> GetSolicitud(int idsolicitud, [FromServices] IGetSoliitudByIdQuery getsolicitud)
        {
            if (idsolicitud == 0)
            {
                return StatusCode(StatusCodes.Status400BadRequest, ResponseApiServices.Response(StatusCodes.Status400BadRequest));
            }
            var data = await getsolicitud.ExecuteAsync(idsolicitud);
            if (data == null)
            {
                return StatusCode(StatusCodes.Status404NotFound,
                 ResponseApiServices.Response(StatusCodes.Status404NotFound, data)
                 );
            }

            return StatusCode(StatusCodes.Status200OK, ResponseApiServices.Response(StatusCodes.Status200OK, data));

        }

        [HttpPost("create-historial")]

        public async Task<IActionResult> CreteHistorial(
            [FromBody] CreateHistorialModel model,
            [FromServices] ICreateHistorialCommand createSolicitudCommand)
        {
            var data = await createSolicitudCommand.ExecuteAsync(model);
            return StatusCode(StatusCodes.Status201Created,
                ResponseApiServices.Response(StatusCodes.Status201Created, data)
                );

        }


        [HttpGet("get-trasabilidad-solicitudById/{idSolicitud}")]
        public async Task<IActionResult> GetTrazaSolicitud(
            int idSolicitud,
            [FromServices] IGetTrasabilidadByIdSolicitudQuery getSolicitud)
        {
            if (idSolicitud == 0)
            {
                return StatusCode(
                    StatusCodes.Status400BadRequest,
                    ResponseApiServices.Response(StatusCodes.Status400BadRequest, "El idSolicitud no puede ser 0.")
                );
            }

            var data = await getSolicitud.ExecuteAsync(idSolicitud);

            if (data == null || !data.Any())
            {
                return StatusCode(
                    StatusCodes.Status404NotFound,
                    ResponseApiServices.Response(StatusCodes.Status404NotFound, "No se encontró trazabilidad para la solicitud especificada.")
                );
            }

            return StatusCode(
                StatusCodes.Status200OK,
                ResponseApiServices.Response(StatusCodes.Status200OK, data)
            );
        }
    }
}
