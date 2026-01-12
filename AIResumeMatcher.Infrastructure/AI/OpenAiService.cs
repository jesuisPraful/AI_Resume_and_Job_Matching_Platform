using AIResumeMatcher.Application.DTOs;
using AIResumeMatcher.Application.Interfaces;
using AIResumeMatcher.Infrastructure.AI.Prompts;
using AIResumeMatcher.Infrastructure.DTOs;
using OpenAI.Chat;
using System.Text.Json;

namespace AIResumeMatcher.Infrastructure.AI
{
    public class OpenAiService : IAIClient
    {
        private readonly ChatClient _client;
        public OpenAiService(string apiKey,string model)
        {
            _client = new ChatClient(model, apiKey);
        }

        public async Task<ResumeAnalysisResultDto> ExtractResumeData(string resumeText)
        {
            var prompt = ResumePromptBuilder.Build(resumeText);
            var result = await GetAiResultAsync<ResumeAIResult>(prompt);

            return new ResumeAnalysisResultDto
            {
                CandidateName = result?.CandidateName,
                YearsOfExperience = result?.YearsOfExperience ?? 0,
                Skills = result?.Skills ?? new()
            };
        }


        public async Task<JobAnalysisResultDto> ExtractJobData(string jobText)
        {
            var prompt = JobPromptBuilder.Build(jobText);
            var result = await GetAiResultAsync<JobAIResult>(prompt);

            return new JobAnalysisResultDto
            {
                RoleTitle = result?.RoleTitle,
                RequiredExperience = result?.RequiredExperience ?? 0,
                RequiredSkills = result?.RequiredSkills ?? new()
            };
        }

        private async Task<T?> GetAiResultAsync<T>(string prompt)
        {
            var messages = new List<ChatMessage>
        {
            new SystemChatMessage("Return valid JSON only."),
            new UserChatMessage(prompt)
        };

            var options = new ChatCompletionOptions
            {
                ResponseFormat = ChatResponseFormat.CreateJsonObjectFormat(),
            };

            var response = await _client.CompleteChatAsync(messages, options);
            var json = response.Value.Content[0].Text;

            return JsonSerializer.Deserialize<T>(json,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        }
    }
}