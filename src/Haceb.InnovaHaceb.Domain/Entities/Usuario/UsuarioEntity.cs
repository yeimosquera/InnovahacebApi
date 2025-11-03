using Haceb.InnovaHaceb.Domain.Entities.Solicitud;


namespace Haceb.InnovaHaceb.Domain.Entities.Usuario
{
    public class UsuarioEntity
    {
        public int IdUsuario { get; set; }
        public string Nombre { get; set; } = null!;
        public string PrimerApellido { get; set; } = null!;
        public string SegundoApellido { get; set; } = null!;
        public string Correo { get; set; } = null!;
        public string Contrasena { get; set; } = null!;
        public ICollection <SolicitudEntity> Solicitudes { get; set; } = new List<SolicitudEntity>();
    }
}
