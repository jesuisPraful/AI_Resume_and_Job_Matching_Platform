namespace AIResumeMatcher.API.Model
{
    public class MatchResponse
    {
        public int MatchScore { get; set; }
        public List<string> MissingSkills { get; set; } = new();
        public string Summary { get; set; } = string.Empty;
    }
}
