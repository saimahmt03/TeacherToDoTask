using TeacherToDoTask.Application.Interfaces;
using TeacherToDoTask.Domain.Enums;

namespace TeacherToDoTask.Application.Teachers
{
    public class TeacherRegistry :  ITeacherRegistry
    {
        private readonly Dictionary<SubjectType, ITeacher> _teachers;

        public TeacherRegistry(IEnumerable<ITeacher> teachers)
        {
            _teachers = new Dictionary<SubjectType, ITeacher>();

            foreach (ITeacher teacher in teachers)
            {
                _teachers.Add(teacher.Subject, teacher);
            }
        }

        public ITeacher GetTeacher(SubjectType subject)
        {
            if (_teachers.TryGetValue(subject, out ITeacher? teacher))
            {
                return teacher;
            }

            throw new InvalidOperationException($"No teacher is registered for subject: {subject}");
        }
    }
}
