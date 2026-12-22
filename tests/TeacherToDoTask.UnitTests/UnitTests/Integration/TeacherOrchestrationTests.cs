using System;
using System.Threading;
using System.Threading.Tasks;
using TeacherToDoTask.Application.Interfaces;
using TeacherToDoTask.Application.Orchestration;
using TeacherToDoTask.Application.Teachers;
using TeacherToDoTask.Domain.Enums;
using TaskStatus = TeacherToDoTask.Domain.Enums.TaskStatus;
using StudentTask = TeacherToDoTask.Domain.Entities.Task;

namespace TeacherToDoTask.UnitTests.Integration
{
    public class TeacherOrchestrationTests
    {
        [Fact]
        public async Task AssignAndProcessAsync_MathematicsTask_CompletesSuccessfully()
        {
            // Arrange

            ITeacher[] teachers =
            {
                new MathTeacher(),
                new EnglishTeacher(),
                new LiteratureTeacher(),
                new HistoryTeacher(),
                new FilipinoTeacher(),
                new ScienceTeacher()
            };

            ITeacherRegistry teacherRegistry =
                new TeacherRegistry(teachers);

            ITaskDispatcher taskDispatcher =
                new TaskDispatcher(teacherRegistry);

            IPrincipalTeacher principalTeacher =
                new PrincipalTeacher(taskDispatcher);

            StudentTask task = new StudentTask(
                Guid.NewGuid(),
                "Algebra Assignment",
                "Solve the given algebraic equations.",
                SubjectType.Mathematics);

            // Act

            var result = await principalTeacher.AssignAndProcessAsync(
                task,
                CancellationToken.None);

            // Assert

            Assert.NotNull(result);
            Assert.True(result.IsSuccessful);
            Assert.Equal(task.Id, result.TaskId);
            Assert.Equal(SubjectType.Mathematics, result.Subject);
            Assert.Equal(TaskStatus.Completed, task.Status);
        }


        [Theory]
        [InlineData(SubjectType.Mathematics)]
        [InlineData(SubjectType.English)]
        [InlineData(SubjectType.Literature)]
        [InlineData(SubjectType.History)]
        [InlineData(SubjectType.Filipino)]
        [InlineData(SubjectType.Science)]
        public async Task AssignAndProcessAsync_ValidSubject_CompletesSuccessfully(SubjectType subject)
        {
            // Arrange

            ITeacher[] teachers =
            {
                new MathTeacher(),
                new EnglishTeacher(),
                new LiteratureTeacher(),
                new HistoryTeacher(),
                new FilipinoTeacher(),
                new ScienceTeacher()
            };

            ITeacherRegistry teacherRegistry =
                new TeacherRegistry(teachers);

            ITaskDispatcher taskDispatcher =
                new TaskDispatcher(teacherRegistry);

            IPrincipalTeacher principalTeacher =
                new PrincipalTeacher(taskDispatcher);

            StudentTask task = new StudentTask(
                Guid.NewGuid(),
                "Subject Assignment",
                "Complete the assigned subject activity.",
                subject);

            // Act

            var result = await principalTeacher.AssignAndProcessAsync(
                task,
                CancellationToken.None);

            // Assert

            Assert.NotNull(result);
            Assert.True(result.IsSuccessful);
            Assert.Equal(task.Id, result.TaskId);
            Assert.Equal(subject, result.Subject);
            Assert.Equal(TaskStatus.Completed, task.Status);
        }
    }
}
