using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Specifications.Users
{
    public class UserBaseSpec : Specification<User>
    {
        protected UserBaseSpec()
        {
            AddInclude(x => x.SubTasks);
            AddInclude(x => x.SoloTasks);
            AddInclude(x => x.Team);
        }
    }
}
