using TeacherToDoTask.Application.Contracts;
using TeacherToDoTask.Application.Interfaces;
using TeacherToDoTask.Domain.Enums;

namespace TeacherToDoTask.Application.Teachers
{
    public class EnglishTeacher : ITeacher
    {
        public SubjectType Subject => SubjectType.English;

        public Task<TaskResult> ProcessAsync(TeacherToDoTask.Domain.Entities.Task task, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            string output =
                $"English Teacher received the assignment: {task.Title}. " +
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
