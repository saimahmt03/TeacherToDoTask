using System;
using System.Threading;
using Microsoft.Extensions.Options;
using TeacherToDoTask.API.Contracts.Requests;
using TeacherToDoTask.Application.Contracts;
using TeacherToDoTask.Application.Interfaces;
using TeacherToDoTask.Application.Orchestration;
using TeacherToDoTask.Application.Teachers;
using TeacherToDoTask.Domain.Enums;
using TeacherToDoTask.Infrastructure.AI.Foundry;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

// Principal Teacher
builder.Services.AddScoped<IPrincipalTeacher, PrincipalTeacher>();

// Teacher Registry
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

// Microsoft Foundry Configuration
builder.Services
    .AddOptions<FoundryAIOptions>()
    .Bind(builder.Configuration.GetSection("AIProviders:Foundry"))
    .Validate(
        options => !string.IsNullOrWhiteSpace(options.Endpoint),
        "Foundry endpoint is required.")
    .Validate(
        options => !string.IsNullOrWhiteSpace(options.DeploymentName),
        "Foundry deployment name is required.")
    .Validate(
        options => !string.IsNullOrWhiteSpace(options.ApiKey),
        "Foundry API key is required.")
    .ValidateOnStart();

// Microsoft Foundry HttpClient
builder.Services.AddHttpClient<FoundryAIModelService>(
    (serviceProvider, httpClient) =>
    {
        IOptions<FoundryAIOptions> options =
            serviceProvider.GetRequiredService<IOptions<FoundryAIOptions>>();

        httpClient.BaseAddress = new Uri(options.Value.Endpoint);
    });

// Register Foundry as the current AI provider
builder.Services.AddTransient<IAIModelService>(
    serviceProvider =>
        serviceProvider.GetRequiredService<FoundryAIModelService>());

var app = builder.Build();

// OpenAPI Configuration
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// Create Task Endpoint
app.MapPost("/api/tasks", async (
    CreateTaskRequest request,
    IPrincipalTeacher principalTeacher,
    CancellationToken cancellationToken) =>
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

// Microsoft Foundry Test Endpoint
app.MapPost("/api/ai/foundry/test", async (
    IAIModelService aiModelService,
    CancellationToken cancellationToken) =>
{
    string systemPrompt =
        "You are a helpful educational assistant.";

    string userPrompt =
        "Explain what an algebraic equation is in simple terms.";

    AIModelResponse result =
        await aiModelService.GenerateResponseAsync(
            systemPrompt,
            userPrompt,
            cancellationToken);

    return Results.Ok(result);
});

app.Run();
