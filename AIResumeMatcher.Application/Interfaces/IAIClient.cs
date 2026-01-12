using AIResumeMatcher.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIResumeMatcher.Application.Interfaces
{
    public interface IAIClient
    {
        Task<ResumeAnalysisResultDto> ExtractResumeData(string resumeText);
        Task<JobAnalysisResultDto> ExtractJobData(string jobDescriptionText);
    }
}
