using TeacherToDoTask.Application.Contracts;

namespace TeacherToDoTask.Application.Interfaces
{
    public interface IPrincipalTeacher
    {
        Task<TaskResult> AssignAndProcessAsync(TeacherToDoTask.Domain.Entities.Task task, CancellationToken cancellationToken);
    }
}
