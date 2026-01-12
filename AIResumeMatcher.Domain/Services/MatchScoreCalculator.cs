using AIResumeMatcher.Domain.Interface;
using AIResumeMatcher.Domain.Model;

namespace AIResumeMatcher.Domain.Services
{
    public class MatchScoreCalculator: IMatchScoreCalculator
    {
        public int CalculateSkillMatchScore(Resume resume, JobDescription jobDescription)
        {
            if (resume?.Skills == null || jobDescription?.RequiredSkills == null)
                return 0;

            if (!jobDescription.RequiredSkills.Any())
                return 0;

            int matchedSkills = resume.Skills
                .Intersect(jobDescription.RequiredSkills, StringComparer.OrdinalIgnoreCase)
                .Count();

            return (int)((double)matchedSkills / jobDescription.RequiredSkills.Count * 100);
        }

    }
}
