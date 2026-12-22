using TeacherToDoTask.Application.Contracts;
using TeacherToDoTask.Application.Interfaces;

namespace TeacherToDoTask.Application.Orchestration
{
    public class TaskDispatcher : ITaskDispatcher
    {
        private readonly ITeacherRegistry _teacherRegistry;

        public TaskDispatcher(ITeacherRegistry teacherRegistry)
        {
            _teacherRegistry = teacherRegistry;
        }

        public async Task<TaskResult> DispatchAsync(
            TeacherToDoTask.Domain.Entities.Task task,
            CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(task);

            cancellationToken.ThrowIfCancellationRequested();

            // Step 1: Find the appropriate teacher.
            ITeacher teacher = _teacherRegistry.GetTeacher(task.Subject);

            // Step 2: Assign the task.
            task.Assign();

            // Step 3: Start task processing.
            task.Start();

            try
            {
                // Step 4: Delegate processing to the teacher.
                TaskResult result = await teacher.ProcessAsync(
                    task,
                    cancellationToken);

                // Step 5: Update task status.
                if (result.IsSuccessful)
                {
                    task.Complete();
                }
                else
                {
                    task.Fail();
                }

                // Step 6: Return the teacher's result.
                return result;
            }
            catch (OperationCanceledException)
            {
                task.Cancel();

                throw;
            }
            catch
            {
                task.Fail();

                throw;
            }
        }
    }
}