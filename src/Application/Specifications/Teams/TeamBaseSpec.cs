using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Specifications.Teams
{
    public class TeamBaseSpec : Specification<Team>
    {
        protected TeamBaseSpec() {
            AddInclude(x => x.Users);
            AddInclude(x => x.MainTasks);
        }
    }
}
