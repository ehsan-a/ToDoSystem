using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Specifications.SubTasks
{
    public class SubTaskBaseSpec:Specification<SubTask>
    {
        protected SubTaskBaseSpec()
        {
            AddInclude(x => x.User);
            AddInclude(x => x.MainTask);
        }
    }
}
