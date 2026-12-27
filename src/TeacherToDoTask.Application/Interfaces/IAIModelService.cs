using TeacherToDoTask.Application.Contracts;

namespace TeacherToDoTask.Application.Interfaces
{
    public interface IAIModelService
    {
        Task<AIModelResponse> GenerateResponseAsync(
            string systemPrompt,
            string userPrompt,
            CancellationToken cancellationToken);
    }
}