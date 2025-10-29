using Entity.Dtos.Security.User;
using Entity.Dtos.Security.UserRol;
using FluentValidation;

namespace Utilities.Helpers.Validations.Security
{
    public class UserRolValidation : AbstractValidator<UserRolDto>
    {
        public UserRolValidation() 
        {
            RuleFor(x => x.UserId)
           .NotEmpty().WithMessage("El Id del usuario es obligatorio");

            RuleFor(x => x.RolId)
                .NotEmpty().WithMessage("El Id del rol es obligatorio");
        }
    }
}
