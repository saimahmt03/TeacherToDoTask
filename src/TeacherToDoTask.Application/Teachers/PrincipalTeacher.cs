using TeacherToDoTask.Application.Contracts;
using TeacherToDoTask.Application.Interfaces;

namespace TeacherToDoTask.Application.Teachers
{
    public class PrincipalTeacher : IPrincipalTeacher
    {
        private readonly ITaskDispatcher _taskDispatcher;

        public PrincipalTeacher(ITaskDispatcher taskDispatcher)
        {
            _taskDispatcher = taskDispatcher;
        }

        public async Task<TaskResult> AssignAndProcessAsync(
            TeacherToDoTask.Domain.Entities.Task task,
            CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(task);

            cancellationToken.ThrowIfCancellationRequested();

            // Delegate task processing to the Task Dispatcher.
            TaskResult result = await _taskDispatcher.DispatchAsync(
                task,
                cancellationToken);

            return result;
        }
    }
}