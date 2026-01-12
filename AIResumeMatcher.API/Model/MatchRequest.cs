using System.ComponentModel.DataAnnotations;

namespace AIResumeMatcher.API.Models
{
    public class MatchRequest
    {
        [Required]
        public string ResumeText { get; set; } = string.Empty;

        [Required]
        public string JobDescriptionText { get; set; } = string.Empty;
    }
}
