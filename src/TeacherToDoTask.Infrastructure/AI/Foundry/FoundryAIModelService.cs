using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Options;
using TeacherToDoTask.Application.Contracts;
using TeacherToDoTask.Application.Interfaces;

namespace TeacherToDoTask.Infrastructure.AI.Foundry
{
    public class FoundryAIModelService : IAIModelService
    {
        private readonly HttpClient _httpClient;
        private readonly FoundryAIOptions _options;

        public FoundryAIModelService(
            HttpClient httpClient,
            IOptions<FoundryAIOptions> options)
        {
            _httpClient = httpClient;
            _options = options.Value;
        }

        public async Task<AIModelResponse> GenerateResponseAsync(
            string systemPrompt,
            string userPrompt,
            CancellationToken cancellationToken)
        {
            HttpRequestMessage request = new HttpRequestMessage(
                HttpMethod.Post,
                "responses");

            request.Headers.Add("api-key", _options.ApiKey);

            var requestBody = new
            {
                model = _options.DeploymentName,
                input = new[]
                {
                    new
                    {
                        role = "system",
                        content = systemPrompt
                    },
                    new
                    {
                        role = "user",
                        content = userPrompt
                    }
                }
            };

            request.Content = JsonContent.Create(requestBody);

            HttpResponseMessage response = await _httpClient.SendAsync(
                request,
                cancellationToken);

            string responseContent = await response.Content.ReadAsStringAsync(
                cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                throw new HttpRequestException(
                    "Microsoft Foundry request failed. " +
                    $"Status: {(int)response.StatusCode}. " +
                    $"Details: {responseContent}");
            }

            using JsonDocument document = JsonDocument.Parse(responseContent);

            JsonElement root = document.RootElement;

            string output = ExtractOutputText(root);

            return new AIModelResponse(
                output,
                _options.DeploymentName);
        }

        private string ExtractOutputText(JsonElement root)
        {
            List<string> outputTexts = new List<string>();

            JsonElement outputItems = root.GetProperty("output");

            foreach (JsonElement outputItem in outputItems.EnumerateArray())
            {
                if (!outputItem.TryGetProperty(
                    "content",
                    out JsonElement contentItems))
                {
                    continue;
                }

                foreach (JsonElement contentItem in contentItems.EnumerateArray())
                {
                    if (contentItem.TryGetProperty(
                        "type",
                        out JsonElement type))
                    {
                        if (type.GetString() == "output_text")
                        {
                            string text = contentItem
                                .GetProperty("text")
                                .GetString();

                            outputTexts.Add(text);
                        }
                    }
                }
            }

            if (outputTexts.Count == 0)
            {
                throw new InvalidOperationException(
                    "Microsoft Foundry returned no text output.");
            }

            return string.Join(Environment.NewLine, outputTexts);
        }
    }
}