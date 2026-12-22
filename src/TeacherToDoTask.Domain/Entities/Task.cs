using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TeacherToDoTask.Domain.Enums;
using TaskStatus = TeacherToDoTask.Domain.Enums.TaskStatus;

namespace TeacherToDoTask.Domain.Entities
{
    public class Task
    {
        public Guid Id { get; private set; }

        public Guid StudentId { get; private set; }

        public string Title { get; private set; }

        public string Description { get; private set; }

        public SubjectType Subject { get; private set; }

        public TaskStatus Status { get; private set; }

        public DateTime CreatedAt { get; private set; }

        public Task(
            Guid studentId,
            string title,
            string description,
            SubjectType subject)
        {
            if (studentId == Guid.Empty)
            {
                throw new ArgumentException(
                    "Student ID is required.",
                    nameof(studentId));
            }

            if (string.IsNullOrWhiteSpace(title))
            {
                throw new ArgumentException(
                    "Task title is required.",
                    nameof(title));
            }

            if (string.IsNullOrWhiteSpace(description))
            {
                throw new ArgumentException(
                    "Task description is required.",
                    nameof(description));
            }

            if (!Enum.IsDefined(typeof(SubjectType), subject))
            {
                throw new ArgumentException(
                    "Invalid task subject.",
                    nameof(subject));
            }

            Id = Guid.NewGuid();
            StudentId = studentId;
            Title = title;
            Description = description;
            Subject = subject;
            Status = TaskStatus.Pending;
            CreatedAt = DateTime.UtcNow;
        }

        public void Assign()
        {
            if (Status != TaskStatus.Pending)
            {
                throw new InvalidOperationException(
                    "Only pending tasks can be assigned.");
            }

            Status = TaskStatus.Assigned;
        }

        public void Start()
        {
            if (Status != TaskStatus.Assigned)
            {
                throw new InvalidOperationException(
                    "Only assigned tasks can be started.");
            }

            Status = TaskStatus.InProgress;
        }

        public void Complete()
        {
            if (Status != TaskStatus.InProgress)
            {
                throw new InvalidOperationException(
                    "Only tasks in progress can be completed.");
            }

            Status = TaskStatus.Completed;
        }

        public void Fail()
        {
            if (Status != TaskStatus.InProgress)
            {
                throw new InvalidOperationException(
                    "Only tasks in progress can be marked as failed.");
            }

            Status = TaskStatus.Failed;
        }

        public void Cancel()
        {
            if (Status != TaskStatus.InProgress)
            {
                throw new InvalidOperationException(
                    "Only tasks in progress can be cancelled.");
            }

            Status = TaskStatus.Cancelled;
        }
    }
}
