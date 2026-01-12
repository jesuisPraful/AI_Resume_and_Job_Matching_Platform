using AIResumeMatcher.Domain.Model;
using AIResumeMatcher.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIResumeMatcher.Application.Services
{
    public class ResumeAnalyzerService:IResumeAnalyzer
    {
        private readonly IAIClient _aiClient;

        public ResumeAnalyzerService(IAIClient aiClient)
        {
            _aiClient = aiClient;
        }

        public async Task<Resume> AnalyzeAsync(string resumeText)
        {
            var aiResult = await _aiClient.ExtractResumeData(resumeText);

            return new Resume(
                aiResult.CandidateName,
                aiResult.YearsOfExperience,
                aiResult.Skills
            );
        }


    }
}
