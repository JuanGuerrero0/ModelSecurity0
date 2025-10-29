using Entity.Dtos.Global;
using Entity.Enum;

namespace Entity.Dtos.Security.Person
{
    public class PersonDto : ABaseDto
    {
        public string Names { get; set; }
        public string LastNames { get; set; }
        public string Nation { get; set; }
        public int Phone { get; set; }
        public GenderEmun Gender { get; set; }
    }
}
