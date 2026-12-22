using TeacherToDoTask.Application.Contracts;

namespace TeacherToDoTask.Application.Interfaces
{
    public interface ITaskDispatcher
    {
        Task<TaskResult> DispatchAsync(TeacherToDoTask.Domain.Entities.Task task, CancellationToken cancellationToken);
    }
}
