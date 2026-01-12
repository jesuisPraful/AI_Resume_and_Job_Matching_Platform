namespace AIResumeMatcher.Domain.Model
{
    public class MatchResult
    {
        public Guid Id { get; private set; }
        public int MatchScore { get; private set; }
        public List<string> MissingSkills { get; private set; }
        public string Summary { get; private set; }

        public MatchResult(int matchScore,List<string> missingSkills,string summary)
        {
            Id = Guid.NewGuid();
            MatchScore = matchScore;
            MissingSkills = missingSkills ?? new List<string>();
            Summary = summary;
        }
    }
}
