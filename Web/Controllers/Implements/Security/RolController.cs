using Business.Interfaces.Commands;
using Business.Interfaces.Querys;
using Entity.Dtos.Security.Rol;
using Entity.Dtos.Security.RolFormPermission;
using Entity.Model.Security;
using Microsoft.AspNetCore.Authorization;
using Web.Controllers.Implements.Abstract;

namespace Web.Controllers.Implements.Security
{
    [Authorize]
    public class RolController
       : GenericController<
       Rol,
       RolDto,
       RolDto>
    {
        public RolController(
            IQueryServices<Rol, RolDto> q,
            ICommandService<Rol, RolDto> c)
          : base(q, c) { }
    }

}
