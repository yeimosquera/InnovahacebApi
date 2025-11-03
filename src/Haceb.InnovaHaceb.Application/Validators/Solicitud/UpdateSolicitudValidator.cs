using FluentValidation;
using Haceb.InnovaHaceb.Application.Database.Solicitud.Commands.CreateSolicitud;
using Haceb.InnovaHaceb.Application.Database.Solicitud.Commands.UpdateSolicitud;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Haceb.InnovaHaceb.Application.Validators.Solicitud
{
    public class UpdateSolicitudValidator : AbstractValidator<UpdateSolicitudModel>
    {
        public UpdateSolicitudValidator()
        {
            RuleFor(x => x.Titulo)
                .NotNull().WithMessage("El título no puede ser nulo.")
                .NotEmpty().WithMessage("El título no puede estar vacío.")
                .MaximumLength(200)
                .WithMessage("El título es obligatorio y no debe exceder los 200 caracteres.");
            RuleFor(x => x.Descripcion)
                .NotNull().WithMessage("La descripción no puede ser nula.")
                .NotEmpty().WithMessage("La descripción no puede estar vacía.")
                .MaximumLength(1000)
                .WithMessage("La descripción es obligatoria y no debe exceder los 1000 caracteres.");
            RuleFor(x => x.IdUsuarioSolicitante)
                .GreaterThan(0)
                .WithMessage("El Id del usuario solicitante debe ser un número positivo mayor que cero.");
            RuleFor(x => x.FechaCreacion)
                .LessThanOrEqualTo(DateTime.UtcNow)
                .WithMessage("La fecha de creación no puede ser una fecha futura.");
        }
    }
}
