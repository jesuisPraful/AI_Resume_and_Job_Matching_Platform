using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIResumeMatcher.Application.DTOs
{
        public class ResumeAnalysisResultDto
        {
            public string CandidateName { get; set; } = string.Empty;

            public int YearsOfExperience { get; set; }

            public List<string> Skills { get; set; } = new();
        }

}
