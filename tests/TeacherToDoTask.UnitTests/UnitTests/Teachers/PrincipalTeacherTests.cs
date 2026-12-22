
using System;
using System.Threading;
using System.Threading.Tasks;
using Moq;
using TeacherToDoTask.Application.Contracts;
using TeacherToDoTask.Application.Interfaces;
using TeacherToDoTask.Application.Teachers;
using TeacherToDoTask.Domain.Enums;

using StudentTask = TeacherToDoTask.Domain.Entities.Task;

namespace TeacherToDoTask.UnitTests.Teachers
{
    public class PrincipalTeacherTests
    {
        [Fact]
        public async Task AssignAndProcessAsync_ValidTask_ReturnsTaskResult()
        {
            // Arrange

            Mock<ITaskDispatcher> mockDispatcher =
                new Mock<ITaskDispatcher>();

            StudentTask task = new StudentTask(
                Guid.NewGuid(),
                "Algebra Assignment",
                "Solve the given algebraic equations.",
                SubjectType.Mathematics);

            TaskResult expectedResult = new TaskResult(
                task.Id,
                SubjectType.Mathematics,
                true,
                "Mathematics task processed successfully.");

            mockDispatcher
                .Setup(dispatcher => dispatcher.DispatchAsync(
                    task,
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(expectedResult);

            PrincipalTeacher principalTeacher =
                new PrincipalTeacher(mockDispatcher.Object);

            // Act

            TaskResult actualResult =
                await principalTeacher.AssignAndProcessAsync(
                    task,
                    CancellationToken.None);

            // Assert

            Assert.Same(expectedResult, actualResult);

            mockDispatcher.Verify(
                dispatcher => dispatcher.DispatchAsync(
                    task,
                    CancellationToken.None),
                Times.Once);
        }

        [Fact]
        public async Task AssignAndProcessAsync_NullTask_ThrowsArgumentNullException()
        {
            // Arrange

            Mock<ITaskDispatcher> mockDispatcher =
                new Mock<ITaskDispatcher>();

            PrincipalTeacher principalTeacher =
                new PrincipalTeacher(mockDispatcher.Object);

            // Act

            Func<Task> action = async () =>
                await principalTeacher.AssignAndProcessAsync(
                    null!,
                    CancellationToken.None);

            // Assert

            await Assert.ThrowsAsync<ArgumentNullException>(action);

            mockDispatcher.Verify(
                dispatcher => dispatcher.DispatchAsync(
                    It.IsAny<StudentTask>(),
                    It.IsAny<CancellationToken>()),
                Times.Never);
        }

        [Fact]
        public async Task AssignAndProcessAsync_CancelledToken_ThrowsOperationCanceledException()
        {
            // Arrange

            Mock<ITaskDispatcher> mockDispatcher =
                new Mock<ITaskDispatcher>();

            PrincipalTeacher principalTeacher =
                new PrincipalTeacher(mockDispatcher.Object);

            using CancellationTokenSource cancellationTokenSource =
                new CancellationTokenSource();

            cancellationTokenSource.Cancel();

            StudentTask task = new StudentTask(
                Guid.NewGuid(),
                "Algebra Assignment",
                "Solve the given algebraic equations.",
                SubjectType.Mathematics);

            // Act

            Func<Task> action = async () =>
                await principalTeacher.AssignAndProcessAsync(
                    task,
                    cancellationTokenSource.Token);

            // Assert

            await Assert.ThrowsAnyAsync<OperationCanceledException>(
                action);

            mockDispatcher.Verify(
                dispatcher => dispatcher.DispatchAsync(
                    It.IsAny<StudentTask>(),
                    It.IsAny<CancellationToken>()),
                Times.Never);
        }
    }
}
