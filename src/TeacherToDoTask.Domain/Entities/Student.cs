using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TeacherToDoTask.Domain.Entities
{
    public class Student
    {
        public Guid Id { get; private set; }

        public string Name { get; private set; }

        public Student(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException(
                    "Student name is required.",
                    nameof(name));
            }

            Id = Guid.NewGuid();
            Name = name;
        }
    }
}
