
using System;
using TeacherToDoTask.Application.Interfaces;
using TeacherToDoTask.Application.Teachers;
using TeacherToDoTask.Domain.Enums;

namespace TeacherToDoTask.UnitTests.Teachers
{
    public class TeacherRegistryTests
    {
        private readonly TeacherRegistry _teacherRegistry;

        public TeacherRegistryTests()
        {
            ITeacher[] teachers =
            {
                new MathTeacher(),
                new EnglishTeacher(),
                new LiteratureTeacher(),
                new HistoryTeacher(),
                new FilipinoTeacher(),
                new ScienceTeacher()
            };

            _teacherRegistry = new TeacherRegistry(teachers);
        }

        [Theory]
        [InlineData(SubjectType.Mathematics, typeof(MathTeacher))]
        [InlineData(SubjectType.English, typeof(EnglishTeacher))]
        [InlineData(SubjectType.Literature, typeof(LiteratureTeacher))]
        [InlineData(SubjectType.History, typeof(HistoryTeacher))]
        [InlineData(SubjectType.Filipino, typeof(FilipinoTeacher))]
        [InlineData(SubjectType.Science, typeof(ScienceTeacher))]
        
        public void GetTeacher_ValidSubject_ReturnsCorrectTeacher(SubjectType subject, Type expectedTeacherType)
        {
            // Act

            ITeacher teacher = _teacherRegistry.GetTeacher(subject);

            // Assert

            Assert.NotNull(teacher);
            Assert.IsType(expectedTeacherType, teacher);
            Assert.Equal(subject, teacher.Subject);
        }

        [Fact]
        public void GetTeacher_UnregisteredSubject_ThrowsInvalidOperationException()
        {
            // Arrange

            SubjectType unregisteredSubject = (SubjectType)999;

            // Act

            Action action = () =>
                _teacherRegistry.GetTeacher(unregisteredSubject);

            // Assert

            InvalidOperationException exception =
                Assert.Throws<InvalidOperationException>(action);

            Assert.Contains(
                "No teacher available for subject",
                exception.Message);
        }
    }
}
