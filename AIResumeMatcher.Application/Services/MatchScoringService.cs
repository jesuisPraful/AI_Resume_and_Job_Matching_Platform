using AIResumeMatcher.Application.Interfaces;
using AIResumeMatcher.Domain.Model;
using AIResumeMatcher.Domain.Services;
using AIResumeMatcher.Domain.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIResumeMatcher.Application.Services
{
    public class MatchScoringService : IMatchScoringService
    {
        private readonly IMatchScoreCalculator _calculator;

        public MatchScoringService(IMatchScoreCalculator calculator)
        {
            _calculator = calculator;
        }

        public MatchResult CalculateMatch(Resume resume,JobDescription jobDescription)
        {
            int score = _calculator.CalculateSkillMatchScore(resume, jobDescription);

            var missingSkills = jobDescription.RequiredSkills.Except(resume.Skills, StringComparer.OrdinalIgnoreCase).ToList();

            return new MatchResult(score,missingSkills,"AI-assisted resume-job matching result");
        }
    }
}
