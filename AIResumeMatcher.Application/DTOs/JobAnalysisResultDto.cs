using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIResumeMatcher.Application.DTOs
{
    public class JobAnalysisResultDto
    {
        public string RoleTitle { get; set; } = string.Empty;

        public int RequiredExperience { get; set; }

        public List<string> RequiredSkills { get; set; } = new();
    }
}

