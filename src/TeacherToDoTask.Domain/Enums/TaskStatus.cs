using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TeacherToDoTask.Domain.Enums
{
    public enum TaskStatus
    {
        Pending = 1,
        Assigned = 2,
        InProgress = 3,
        Completed = 4,
        Failed = 5,
        Cancelled = 6
    }
}
