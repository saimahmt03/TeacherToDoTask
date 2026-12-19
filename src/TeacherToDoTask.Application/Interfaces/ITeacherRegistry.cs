using TeacherToDoTask.Domain.Enums;

namespace TeacherToDoTask.Application.Interfaces
{
    public interface ITeacherRegistry
    {
        ITeacher GetTeacher(SubjectType subject);
    }
}
