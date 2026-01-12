using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIResumeMatcher.Application.DTOs
{
    public class MatchResultDto
    {
        public int MatchScore { get; set; }

        public List<string> MatchedSkills { get; set; } = new();

        public List<string> MissingSkills { get; set; } = new();

        public string ResumeImprovementSuggestions { get; set; } = string.Empty;
    }
}

