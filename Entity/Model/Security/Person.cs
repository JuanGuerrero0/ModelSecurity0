using Entity.Enum;
using Entity.Model.Global;

namespace Entity.Model.Security
{
    public class Person : ABaseEntity
    {
        public string Names { get; set; }
        public string LastNames { get; set; }
        public string Nation { get; set; }
        public long Phone { get; set; }
        public GenderEmun Gender { get; set; }
        public int Age { get; set; }
    }
}
