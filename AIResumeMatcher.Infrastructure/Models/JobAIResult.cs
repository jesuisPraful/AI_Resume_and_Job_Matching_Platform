using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIResumeMatcher.Infrastructure.DTOs
{
    public class JobAIResult
    {
        public string RoleTitle { get; set; }
        public int RequiredExperience { get; set; }
        public List<string> RequiredSkills { get; set; } = new();
    }
}
