using TeacherToDoTask.Application.Contracts;
using TeacherToDoTask.Application.Interfaces;
using TeacherToDoTask.Domain.Enums;

namespace TeacherToDoTask.Application.Teachers
{
    public class MathTeacher : ITeacher
    {
        public SubjectType Subject => SubjectType.Mathematics;

        public Task<TaskResult> ProcessAsync(TeacherToDoTask.Domain.Entities.Task task, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            string output =
                $"Math Teacher received the assignment: {task.Title}. " +
                $"Task description: {task.Description}";

            TaskResult result = new TaskResult(
                task.Id,
                Subject,
                true,
                output);

            return Task.FromResult(result);
        }
    }
}
