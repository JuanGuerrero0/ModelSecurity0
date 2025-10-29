using Business.Interfaces.Commands;
using Business.Interfaces.Querys;
using Entity.Dtos.Security.UserRol;
using Entity.Model.Security;
using Microsoft.AspNetCore.Authorization;
using Web.Controllers.Implements.Abstract;

namespace Web.Controllers.Implements.Security
{
    [Authorize]
    public class UserRolController
       : GenericController<
       UserRol,
       UserRolDto,
       UserRolDto>
    {
        public UserRolController(
            IQueryServices<UserRol, UserRolDto> q,
            ICommandService<UserRol, UserRolDto> c)
          : base(q, c) { }
    }

}
