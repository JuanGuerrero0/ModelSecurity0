using Entity.Dtos.Security.Person;
using FluentValidation;

namespace Utilities.Helpers.Validations.Security
{
    public class PersonValidator : AbstractValidator<PersonDto>
    {
        public PersonValidator()
        {
            RuleFor(x => x.Names)
           .NotEmpty().WithMessage("El nombre de la persona es obligatorio");

            RuleFor(x => x.Phone)
                .NotEmpty().WithMessage("El numero telefonico es obligatorio");
     
        }
    }
}
