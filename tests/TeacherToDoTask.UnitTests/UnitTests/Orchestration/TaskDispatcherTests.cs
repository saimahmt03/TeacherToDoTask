using Moq;
using TeacherToDoTask.Application.Contracts;
using TeacherToDoTask.Application.Interfaces;
using TeacherToDoTask.Application.Orchestration;
using TeacherToDoTask.Application.Teachers;
using TeacherToDoTask.Domain.Enums;
using StudentTask = TeacherToDoTask.Domain.Entities.Task;
using TaskStatus = TeacherToDoTask.Domain.Enums.TaskStatus;

namespace TeacherToDoTask.UnitTests.Orchestration
{
    public class TaskDispatcherTests
    {
        [Fact]
        public async Task DispatchAsync_MathematicsTask_CompletesSuccessfully()
        {
            // Arrange

            Mock<ITeacherRegistry> mockRegistry = new Mock<ITeacherRegistry>();

            MathTeacher mathTeacher = new MathTeacher();

            mockRegistry
                .Setup(registry => registry.GetTeacher(
                    SubjectType.Mathematics))
                .Returns(mathTeacher);

            TaskDispatcher dispatcher = new TaskDispatcher(mockRegistry.Object);

            StudentTask task = new StudentTask(
                Guid.NewGuid(),
                "Algebra Assignment",
                "Solve the given algebraic equations.",
                SubjectType.Mathematics);

            // Act

            TaskResult result = await dispatcher.DispatchAsync(task, CancellationToken.None);

            // Assert

            Assert.True(result.IsSuccessful);

            Assert.Equal(TaskStatus.Completed, task.Status);

            mockRegistry.Verify(
                registry => registry.GetTeacher(
                    SubjectType.Mathematics),
                Times.Once);
        }

        [Fact]
        public async Task DispatchAsync_UnsuccessfulProcessing_MarksTaskAsFailed()
        {
            // Arrange

            Mock<ITeacherRegistry> mockRegistry =
                new Mock<ITeacherRegistry>();

            Mock<ITeacher> mockTeacher =
                new Mock<ITeacher>();

            mockTeacher
                .Setup(teacher => teacher.Subject)
                .Returns(SubjectType.Mathematics);

            // Configure the teacher to return an unsuccessful result.
            mockTeacher
                .Setup(teacher => teacher.ProcessAsync(
                    It.IsAny<StudentTask>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(new TaskResult(
                    Guid.NewGuid(),
                    SubjectType.Mathematics,
                    false,
                    "Mathematics task processing failed.",
                    "Unable to solve the given equations."));

            mockRegistry
                .Setup(registry => registry.GetTeacher(
                    SubjectType.Mathematics))
                .Returns(mockTeacher.Object);

            TaskDispatcher dispatcher = new TaskDispatcher(
                mockRegistry.Object);

            StudentTask task = new StudentTask(
                Guid.NewGuid(),
                "Algebra Assignment",
                "Solve the given algebraic equations.",
                SubjectType.Mathematics);

            // Act

            TaskResult result = await dispatcher.DispatchAsync(
                task,
                CancellationToken.None);

            // Assert

            Assert.False(result.IsSuccessful);

            Assert.Equal(
                "Unable to solve the given equations.",
                result.ErrorMessage);

            Assert.Equal(
                TaskStatus.Failed,
                task.Status);

            mockTeacher.Verify(
                teacher => teacher.ProcessAsync(
                    task,
                    CancellationToken.None),
                Times.Once);
        }

        [Fact]
        public async Task DispatchAsync_CancelledProcessing_MarksTaskAsCancelled()
        {
            // Arrange

            Mock<ITeacherRegistry> mockRegistry =
                new Mock<ITeacherRegistry>();

            Mock<ITeacher> mockTeacher =
                new Mock<ITeacher>();

            mockTeacher
                .Setup(teacher => teacher.Subject)
                .Returns(SubjectType.Mathematics);

            mockTeacher
                .Setup(teacher => teacher.ProcessAsync(
                    It.IsAny<StudentTask>(),
                    It.IsAny<CancellationToken>()))
                .ThrowsAsync(new OperationCanceledException());

            mockRegistry
                .Setup(registry => registry.GetTeacher(
                    SubjectType.Mathematics))
                .Returns(mockTeacher.Object);

            TaskDispatcher dispatcher = new TaskDispatcher(
                mockRegistry.Object);

            StudentTask task = new StudentTask(
                Guid.NewGuid(),
                "Algebra Assignment",
                "Solve the given algebraic equations.",
                SubjectType.Mathematics);

            // Act

            Func<Task> action = async () =>
                await dispatcher.DispatchAsync(
                    task,
                    CancellationToken.None);

            // Assert

            await Assert.ThrowsAnyAsync<OperationCanceledException>(action);

            Assert.Equal(
                TaskStatus.Cancelled,
                task.Status);
        }

        [Fact]
        public async Task DispatchAsync_TeacherNotFound_LeavesTaskPending()
        {
            // Arrange

            Mock<ITeacherRegistry> mockRegistry =
                new Mock<ITeacherRegistry>();

            mockRegistry
                .Setup(registry => registry.GetTeacher(
                    SubjectType.Mathematics))
                .Throws(new InvalidOperationException(
                    "No teacher available for subject: Mathematics"));

            TaskDispatcher dispatcher = new TaskDispatcher(
                mockRegistry.Object);

            StudentTask task = new StudentTask(
                Guid.NewGuid(),
                "Algebra Assignment",
                "Solve the given algebraic equations.",
                SubjectType.Mathematics);

            // Act

            Func<Task> action = async () =>
                await dispatcher.DispatchAsync(
                    task,
                    CancellationToken.None);

            // Assert

            await Assert.ThrowsAsync<InvalidOperationException>(action);

            Assert.Equal(
                TaskStatus.Pending,
                task.Status);

            mockRegistry.Verify(
                registry => registry.GetTeacher(
                    SubjectType.Mathematics),
                Times.Once);
        }

        [Fact]
        public async Task DispatchAsync_TaskAlreadyInProgress_ThrowsInvalidOperationException()
        {
            // Arrange
            Mock<ITeacherRegistry> mockRegistry =
                new Mock<ITeacherRegistry>();

            mockRegistry
                .Setup(registry => registry.GetTeacher(
                    SubjectType.Mathematics))
                .Returns(new MathTeacher());

            TaskDispatcher dispatcher =
                new TaskDispatcher(mockRegistry.Object);

            StudentTask task = new StudentTask(
                Guid.NewGuid(),
                "Algebra Assignment",
                "Solve the given algebraic equations.",
                SubjectType.Mathematics);

            // Move the task to InProgress before dispatching.
            task.Assign();
            task.Start();

            // Act
            Func<Task> action = async () =>
                await dispatcher.DispatchAsync(
                    task,
                    CancellationToken.None);

            // Assert
            await Assert.ThrowsAsync<InvalidOperationException>(action);

            Assert.Equal(TaskStatus.InProgress, task.Status);
        }

        [Fact]
        public async Task DispatchAsync_TeacherThrowsException_MarksTaskAsFailed()
        {
            // Arrange
            Mock<ITeacherRegistry> mockRegistry =
                new Mock<ITeacherRegistry>();

            Mock<ITeacher> mockTeacher =
                new Mock<ITeacher>();

            mockTeacher
                .Setup(teacher => teacher.Subject)
                .Returns(SubjectType.Mathematics);

            mockTeacher
                .Setup(teacher => teacher.ProcessAsync(
                    It.IsAny<StudentTask>(),
                    It.IsAny<CancellationToken>()))
                .ThrowsAsync(new Exception("Unexpected processing error."));

            mockRegistry
                .Setup(registry => registry.GetTeacher(
                    SubjectType.Mathematics))
                .Returns(mockTeacher.Object);

            TaskDispatcher dispatcher =
                new TaskDispatcher(mockRegistry.Object);

            StudentTask task = new StudentTask(
                Guid.NewGuid(),
                "Algebra Assignment",
                "Solve the given algebraic equations.",
                SubjectType.Mathematics);

            // Act
            Func<Task> action = async () =>
                await dispatcher.DispatchAsync(
                    task,
                    CancellationToken.None);

            // Assert
            Exception exception =
                await Assert.ThrowsAsync<Exception>(action);

            Assert.Equal("Unexpected processing error.", exception.Message);
            Assert.Equal(TaskStatus.Failed, task.Status);
        }
    }
}
