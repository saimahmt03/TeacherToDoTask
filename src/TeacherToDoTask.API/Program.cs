using System.Threading;
using TeacherToDoTask.API.Contracts.Requests;
using TeacherToDoTask.Application.Interfaces;
using TeacherToDoTask.Application.Orchestration;
using TeacherToDoTask.Application.Teachers;
using TeacherToDoTask.Domain.Enums;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

builder.Services.AddScoped<IPrincipalTeacher, PrincipalTeacher>();
builder.Services.AddScoped<ITeacherRegistry, TeacherRegistry>();

// Task Dispatcher
builder.Services.AddScoped<ITaskDispatcher, TaskDispatcher>();

// Specialized Teachers
builder.Services.AddScoped<ITeacher, MathTeacher>();
builder.Services.AddScoped<ITeacher, EnglishTeacher>();
builder.Services.AddScoped<ITeacher, LiteratureTeacher>();
builder.Services.AddScoped<ITeacher, HistoryTeacher>();
builder.Services.AddScoped<ITeacher, FilipinoTeacher>();
builder.Services.AddScoped<ITeacher, ScienceTeacher>();

var app = builder.Build();

// OpenAPI configuration
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// Register API endpoint
app.MapPost("/api/tasks", async (CreateTaskRequest request, IPrincipalTeacher principalTeacher, CancellationToken cancellationToken) =>
{
    // Step 1: Validate the incoming request.
    if (request.StudentId == Guid.Empty)
    {
        return Results.BadRequest(new
        {
            Message = "Student ID is required."
        });
    }

    if (string.IsNullOrWhiteSpace(request.Title))
    {
        return Results.BadRequest(new
        {
            Message = "Task title is required."
        });
    }

    if (string.IsNullOrWhiteSpace(request.Description))
    {
        return Results.BadRequest(new
        {
            Message = "Task description is required."
        });
    }

    if (!Enum.IsDefined(typeof(SubjectType), request.Subject))
    {
        return Results.BadRequest(new
        {
            Message = "Invalid task subject."
        });
    }

    // Step 2: Create the Domain task.
    TeacherToDoTask.Domain.Entities.Task task =
        new TeacherToDoTask.Domain.Entities.Task(
            request.StudentId,
            request.Title,
            request.Description,
            request.Subject);

    // Step 3: Delegate processing to the Principal Teacher.
    var result = await principalTeacher.AssignAndProcessAsync(
        task,
        cancellationToken);

    // Step 4: Return the processing result.
    return Results.Ok(result);
});

app.Run();