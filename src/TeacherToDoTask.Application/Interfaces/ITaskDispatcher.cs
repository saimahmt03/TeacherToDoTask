using TeacherToDoTask.Application.Contracts;
using TeacherToDoTask.Domain.Entities;

namespace TeacherToDoTask.Application.Interfaces
{
    public interface ITaskDispatcher
    {
        Task<TaskResult> DispatchAsync(TeacherToDoTask.Domain.Entities.Task task, CancellationToken cancellationToken);
    }
}
