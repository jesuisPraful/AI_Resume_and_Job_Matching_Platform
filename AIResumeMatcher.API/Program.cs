using AIResumeMatcher.Application.Interfaces;
using AIResumeMatcher.Application.Services;
using AIResumeMatcher.Domain.Interface;
using AIResumeMatcher.Domain.Services;
using AIResumeMatcher.Infrastructure.AI;

namespace AIResumeMatcher.API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddControllers();

            
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            builder.Services.AddScoped<IAIClient>(sp =>
            {
                var openAiConfig = builder.Configuration.GetSection("OpenAI");

                var apiKey = openAiConfig["ApiKey"] ?? "";
                var model = openAiConfig["Model"] ?? "gpt-4o-mini";

                if (string.IsNullOrEmpty(apiKey))
                {
                    throw new InvalidOperationException("OpenAI ApiKey is missing!");
                }

                return new OpenAiService(apiKey, model);
            });


            builder.Services.AddScoped<IJobAnalyzer, JobAnalyzerService>();
            builder.Services.AddScoped<IMatchScoringService, MatchScoringService>();
            builder.Services.AddScoped<IResumeAnalyzer, ResumeAnalyzerService>();
            builder.Services.AddScoped<IMatchScoreCalculator, MatchScoreCalculator>();





            var app = builder.Build();

            
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
