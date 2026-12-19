using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TeacherToDoTask.Domain.Enums;

namespace TeacherToDoTask.Domain.Entities
{
    public class Teacher
    {
        public Guid Id { get; private set; }

        public string Name { get; private set; }

        public SubjectType Subject { get; private set; }

        public Teacher(string name, SubjectType subject)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException(
                    "Teacher name is required.",
                    nameof(name));
            }

            if (!Enum.IsDefined(typeof(SubjectType), subject))
            {
                throw new ArgumentException(
                    "Invalid teacher specialization.",
                    nameof(subject));
            }

            Id = Guid.NewGuid();
            Name = name;
            Subject = subject;
        }
    }
}
