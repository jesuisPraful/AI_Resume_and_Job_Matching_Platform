using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIResumeMatcher.Infrastructure.DTOs
{
    public class ResumeAIResult
    {
        public string CandidateName { get; set; }
        public int YearsOfExperience { get; set; }
        public List<string> Skills { get; set; } = new();
    }
}
