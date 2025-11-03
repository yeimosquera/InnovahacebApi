using AutoMapper;
using Haceb.InnovaHaceb.Application.Database.Solicitud.Commands.CreateHistorial;
using Haceb.InnovaHaceb.Application.Database.Solicitud.Commands.CreateSolicitud;
using Haceb.InnovaHaceb.Application.Database.Solicitud.Commands.UpdateSolicitud;
using Haceb.InnovaHaceb.Application.Database.Solicitud.Queries.GetAllSolicitud;
using Haceb.InnovaHaceb.Application.Database.Solicitud.Queries.GetSoliitudById;
using Haceb.InnovaHaceb.Application.Database.Solicitud.Queries.GetTrasabilidadByIdSolicitud;
using Haceb.InnovaHaceb.Application.Database.Usuario.Queries.GetUserByUsurioAndContrasena;
using Haceb.InnovaHaceb.Domain.Entities.Solicitud;
using Haceb.InnovaHaceb.Domain.Entities.Usuario;


namespace Haceb.InnovaHaceb.Application.Cofiguration
{
    public class MapperProfile: Profile
    {
        public MapperProfile() { 
            CreateMap<SolicitudEntity, CreateSolicitudModel>().ReverseMap();
            CreateMap<SolicitudEntity, UpdateSolicitudModel>().ReverseMap();
            CreateMap<SolicitudEntity, GetAllSolicitudModel>().ReverseMap();
            CreateMap<SolicitudEntity, GetSoliitudByIdModel>().ReverseMap();
            CreateMap<HistorialSolicitudEntity, CreateHistorialModel>().ReverseMap();
            CreateMap<UsuarioEntity, GetUserByUsuarioAndContrasenaModel>().ReverseMap();
            CreateMap<HistorialSolicitudEntity, GetTrasabilidadByIdSolicitudModel>();


        }
    }
}
