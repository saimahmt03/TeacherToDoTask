using TeacherToDoTask.Application.Contracts;
using TeacherToDoTask.Application.Interfaces;
using TeacherToDoTask.Domain.Enums;

namespace TeacherToDoTask.Application.Teachers
{
    public class FilipinoTeacher : ITeacher
    {
        public SubjectType Subject => SubjectType.Filipino;

        public Task<TaskResult> ProcessAsync(TeacherToDoTask.Domain.Entities.Task task, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            string output =
                $"Filipino Teacher received the assignment: {task.Title}. " +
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
