using TeacherToDoTask.Domain.Enums;

namespace TeacherToDoTask.Application.Interfaces
{
    public interface ITeacher
    {
        SubjectType Subject { get; }

        Task<TaskResult> ProcessAsync(TeacherToDoTask.Domain.Entities.Task task, CancellationToken cancellationToken);
    }
}
