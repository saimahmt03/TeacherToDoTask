using TeacherToDoTask.Application.Interfaces;
using TeacherToDoTask.Application.Orchestration;
using TeacherToDoTask.Application.Teachers;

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

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.Run();