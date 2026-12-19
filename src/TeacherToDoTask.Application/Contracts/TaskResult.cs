using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TeacherToDoTask.Domain.Enums;

namespace TeacherToDoTask.Application.Interfaces
{
    public class TaskResult
    {
        public Guid TaskId { get; private set; }

        public SubjectType Subject { get; private set; }

        public bool IsSuccessful { get; private set; }

        public string Output { get; private set; }

        public string? ErrorMessage { get; private set; }

        public TaskResult(Guid taskId, SubjectType subject, bool isSuccessful, string output, string? errorMessage = null)
        {
            TaskId = taskId;
            Subject = subject;
            IsSuccessful = isSuccessful;
            Output = output;
            ErrorMessage = errorMessage;
        }
    }
}


