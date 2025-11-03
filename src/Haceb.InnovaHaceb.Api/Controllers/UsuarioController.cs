using FluentValidation;
using Haceb.InnovaHaceb.Application.Database.Solicitud.Commands.UpdateSolicitud;
using Haceb.InnovaHaceb.Application.Database.Usuario.Queries.GetUserByUsurioAndContrasena;
using Haceb.InnovaHaceb.Application.Database.Usuario.Queries.GetUserByUsuarioAndContrasena;
using Haceb.InnovaHaceb.Application.Exceptions;
using Haceb.InnovaHaceb.Application.External.GetTokenJWT;
using Haceb.InnovaHaceb.Application.Features;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;

namespace Haceb.InnovaHaceb.Api.Controllers
{

    [Route("api/v1/Usuario")]
    [ApiController]
    [TypeFilter(typeof(ExceptionManager))]

    public class UsuarioController : Controller
    {
        public  UsuarioController()
        {
        }
       
       
        [HttpPost("login")]
        public async Task<IActionResult> GetUsuario(
        [FromBody] UsuarioLoginRequest request,
        [FromServices] IGetUserByUsuarioAndContrasenaQuery getusuario,
         [FromServices] IValidator<(string, string)> validator,
        [FromServices] IGetTokenJWTService getTokenJWTService
    )
            {
                // Validar datos de entrada
                var validationResult = await validator.ValidateAsync((request.Correo, request.Contrasena));
                if (!validationResult.IsValid)
                {
                    return StatusCode(StatusCodes.Status400BadRequest,
                        ResponseApiServices.Response(StatusCodes.Status400BadRequest, validationResult.Errors)
                    );
                }

                // Consultar usuario
                var data = await getusuario.ExecuteAsync(request.Correo, request.Contrasena);

                if (data == null)
                {
                    return StatusCode(StatusCodes.Status200OK,
                        ResponseApiServices.Response(StatusCodes.Status204NoContent)
                    );
                }

                // Generar token
                data.Token = getTokenJWTService.Execute(data.IdUsuario.ToString());

                return StatusCode(StatusCodes.Status200OK,
                    ResponseApiServices.Response(StatusCodes.Status200OK, data)
                );
            }


        }
}
