using AIResumeMatcher.Domain.Model;

namespace AIResumeMatcher.Application.Interfaces
{
    public interface IResumeAnalyzer
    {
        Task<Resume> AnalyzeAsync(string resumeText);
    }
}
