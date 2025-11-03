
namespace Haceb.InnovaHaceb.Application.Database.Usuario.Queries.GetUserByUsurioAndContrasena
{
    public interface IGetUserByUsuarioAndContrasenaQuery
    {
        Task<GetUserByUsuarioAndContrasenaModel> ExecuteAsync(string correo, string contrasena);
    }
}
