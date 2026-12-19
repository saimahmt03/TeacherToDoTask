using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TeacherToDoTask.Domain.Entities
{
    public class TaskAssignment
    {
        public Guid Id { get; private set; }

        public Guid TaskId { get; private set; }

        public Guid TeacherId { get; private set; }

        public DateTime AssignedAt { get; private set; }

        public TaskAssignment(Guid taskId, Guid teacherId)
        {
            if (taskId == Guid.Empty)
            {
                throw new ArgumentException(
                    "Task ID is required.",
                    nameof(taskId));
            }

            if (teacherId == Guid.Empty)
            {
                throw new ArgumentException(
                    "Teacher ID is required.",
                    nameof(teacherId));
            }

            Id = Guid.NewGuid();
            TaskId = taskId;
            TeacherId = teacherId;
            AssignedAt = DateTime.UtcNow;
        }
    }
}
