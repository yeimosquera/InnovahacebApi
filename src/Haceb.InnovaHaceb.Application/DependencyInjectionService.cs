using AutoMapper;
using Haceb.InnovaHaceb.Application.Cofiguration;
using Haceb.InnovaHaceb.Application.Database.Solicitud.Commands.CreateHistorial;
using Haceb.InnovaHaceb.Application.Database.Solicitud.Commands.CreateSolicitud;
using Haceb.InnovaHaceb.Application.Database.Solicitud.Commands.DeleteSolicitud;
using Haceb.InnovaHaceb.Application.Database.Solicitud.Commands.UpdateSolicitud;
using Haceb.InnovaHaceb.Application.Database.Solicitud.Queries.GetAllSolicitud;
using Haceb.InnovaHaceb.Application.Database.Solicitud.Queries.GetSoliitudById;
using Haceb.InnovaHaceb.Application.Database.Solicitud.Queries.GetTrasabilidadByIdSolicitud;
using Haceb.InnovaHaceb.Application.Database.Usuario.Queries.GetUserByUsurioAndContrasena;
using Haceb.InnovaHaceb.Application.Validators.Solicitud;
using Haceb.InnovaHaceb.Application.Validators.Usuario;
using Microsoft.Extensions.DependencyInjection;

namespace Haceb.InnovaHaceb.Application
{
    public static class DependencyInjectionService
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            var mapperConfig = new  MapperConfiguration (cfg =>
            {
                cfg.AddProfile(new MapperProfile());
            });

            #region Solicitud Services
            services.AddSingleton(mapperConfig.CreateMapper());
            services.AddTransient<ICreateSolicitudCommand, CreateSolicitudCommand>();
            services.AddTransient<IUpdateSolicitudCommad, UpdateSolicitudCommad>();
            services.AddTransient<IDeleteSolicitudComand, DeleteSolicitudComand>();
            services.AddTransient<IGetAllSolicitudQuery, GetAllSolicitudQuery>();
            services.AddTransient<IGetSoliitudByIdQuery, GetSoliitudByIdQuery>();
            services.AddTransient<IGetUserByUsuarioAndContrasenaQuery, GetUserByUsuarioAndContrasenaQuery>();
            services.AddTransient<ICreateHistorialCommand, CreateHistorialCommand>();
            services.AddTransient<IGetTrasabilidadByIdSolicitudQuery, GetTrasabilidadByIdSolicitudQuery>();

            #endregion

            #region Validaciones
            services.AddScoped<FluentValidation.IValidator<CreateSolicitudModel>, CreateSolicitudValidator>();
            services.AddScoped<FluentValidation.IValidator<UpdateSolicitudModel>, UpdateSolicitudValidator>();
            services.AddScoped<FluentValidation.IValidator<(string, string)>, LoginValidator>();

            #endregion


            return services;
        }
    }
}
