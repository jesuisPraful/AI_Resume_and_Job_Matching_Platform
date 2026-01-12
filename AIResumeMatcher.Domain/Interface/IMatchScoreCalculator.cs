using AIResumeMatcher.Domain.Model;

namespace AIResumeMatcher.Domain.Interface
{
    public interface IMatchScoreCalculator
    {
        int CalculateSkillMatchScore(Resume resume, JobDescription jobDescription);
    }
}
