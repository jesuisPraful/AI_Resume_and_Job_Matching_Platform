namespace AIResumeMatcher.Domain.Model
{
    public class Resume
    {
        public Guid Id { get; private set; }
        public string CandidateName { get; private set; }
        public int YearsOfExperience { get; private set; }

        public List<string> Skills { get; private set; }

        public Resume(string candidateName,int yearsOfExperience,List<string> skills)
        {
            Id = Guid.NewGuid();
            CandidateName = candidateName;
            YearsOfExperience = yearsOfExperience;
            Skills = skills ?? new List<string>();
        }
    }
}
