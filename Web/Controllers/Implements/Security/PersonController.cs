using Business.Interfaces.Commands;
using Business.Interfaces.Querys;
using Entity.Dtos.Security.Person;
using Entity.Model.Security;
using Microsoft.AspNetCore.Authorization;
using Web.Controllers.Implements.Abstract;

namespace Web.Controllers.Implements.Security
{
    [Authorize]
    public class PersonController
       : GenericController<
       Person,
       PersonDto,
       PersonDto>
    {
        public PersonController(
            IQueryServices<Person, PersonDto> q,
            ICommandService<Person, PersonDto> c)
          : base(q, c) { }
    }

}
