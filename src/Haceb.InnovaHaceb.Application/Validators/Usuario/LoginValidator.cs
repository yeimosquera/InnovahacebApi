

using FluentValidation;
using Haceb.InnovaHaceb.Application.Database.Solicitud.Commands.UpdateSolicitud;

namespace Haceb.InnovaHaceb.Application.Validators.Usuario
{
    public class LoginValidator : AbstractValidator<(string,string)>
    {
        public LoginValidator() { 
        
           RuleFor(x => x.Item1).NotEmpty().WithMessage("El usuario no puede estar vacio");
           RuleFor(x => x.Item2).NotEmpty().WithMessage("La contraseña no puede estar vacia");
        

        }
    }
}
