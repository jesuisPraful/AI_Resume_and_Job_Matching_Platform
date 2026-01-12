using AIResumeMatcher.Application.Interfaces;
using AIResumeMatcher.Domain.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIResumeMatcher.Application.Services
{
    public class JobAnalyzerService : IJobAnalyzer
    {
        private readonly IAIClient _aiClient;

        public JobAnalyzerService(IAIClient aiClient)
        {
            _aiClient = aiClient;
        }

        public async Task<JobDescription> AnalyzeAsync(string jobDescriptionText)
        {
            var aiResult = await _aiClient.ExtractJobData(jobDescriptionText);

            return new JobDescription(aiResult.RoleTitle,aiResult.RequiredExperience,aiResult.RequiredSkills);
        }
    }
}
