using TeacherToDoTask.Application.Interfaces;
using TeacherToDoTask.Domain.Enums;

namespace TeacherToDoTask.Application.Teachers
{
    public class TeacherRegistry : ITeacherRegistry
    {
        private readonly IEnumerable<ITeacher> _teachers;

        public TeacherRegistry(IEnumerable<ITeacher> teachers)
        {
            ArgumentNullException.ThrowIfNull(teachers);

            _teachers = teachers;
        }

        public ITeacher GetTeacher(SubjectType subject)
        {
            ITeacher? teacher = _teachers.FirstOrDefault(teacher => teacher.Subject == subject);

            if (teacher == null)
            {
                throw new InvalidOperationException($"No teacher available for subject: {subject}");
            }

            return teacher;
        }
    }
}
