using System;
using TeacherToDoTask.Domain.Enums;

namespace TeacherToDoTask.API.Contracts.Requests
{
    public class CreateTaskRequest
    {
        public Guid StudentId { get; set; }

        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public SubjectType Subject { get; set; }
    }
}
