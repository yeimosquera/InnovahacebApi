using AutoMapper;


namespace Haceb.InnovaHaceb.Application.Database.Usuario.Queries.GetUserByUsurioAndContrasena
{
    public class GetUserByUsuarioAndContrasenaQuery: IGetUserByUsuarioAndContrasenaQuery
    {
        private readonly IDataBaseSevice _dataBaseSevice;
        private readonly IMapper _mapper;
        public GetUserByUsuarioAndContrasenaQuery(IDataBaseSevice dataBaseSevice, IMapper mapper)
        {
            _dataBaseSevice = dataBaseSevice;
            _mapper = mapper;
        }
        public async Task<GetUserByUsuarioAndContrasenaModel> ExecuteAsync(string correo, string contrasena)
        {
            var userEntity =  _dataBaseSevice.Usuarios.FirstOrDefault(x => x.Correo == correo && x.Contrasena == contrasena);
            var result = _mapper.Map<GetUserByUsuarioAndContrasenaModel>(userEntity);
            return result;
        }
    }
}
