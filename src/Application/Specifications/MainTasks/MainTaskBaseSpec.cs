using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Specifications.MainTasks
{
    public class MainTaskBaseSpec : Specification<MainTask>
    {
        protected MainTaskBaseSpec()
        {
            AddInclude(x => x.SubTasks);
            AddInclude(x => x.Team);
        }
    }
}
