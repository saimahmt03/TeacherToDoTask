using TeacherToDoTask.Application.Contracts;
using TeacherToDoTask.Application.Interfaces;

namespace TeacherToDoTask.Application.Teachers
{
    public class PrincipalTeacher : IPrincipalTeacher
    {
        private readonly ITeacherRegistry _teacherRegistry;

        public PrincipalTeacher(ITeacherRegistry teacherRegistry)
        {
            _teacherRegistry = teacherRegistry;
        }

        public async Task<TaskResult> AssignAndProcessAsync(TeacherToDoTask.Domain.Entities.Task task, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            // Find the appropriate subject teacher.
            ITeacher teacher = _teacherRegistry.GetTeacher(task.Subject);

            // Update the task status.
            task.Assign();
            task.Start();

            try
            {
                // Delegate the assignment to the selected teacher.
                TaskResult result = await teacher.ProcessAsync(task, cancellationToken);

                // Update the task based on the teacher's result.
                if (result.IsSuccessful)
                {
                    task.Complete();
                }
                else
                {
                    task.Fail();
                }

                return result;
            }
            catch
            {
                task.Fail();
                throw;
            }
        }
    }
}
