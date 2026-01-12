namespace AIResumeMatcher.Domain.Model
{
    public class JobDescription
    {
        public Guid Id { get; private set; }
        public string Role { get; private set; }
        public int RequiredExperience { get; private set; }

        public List<string> RequiredSkills { get; private set; }

        public JobDescription(string role,int requiredExperience,List<string> requiredSkills)
        {
            Id = Guid.NewGuid();
            Role = role;
            RequiredExperience = requiredExperience;
            RequiredSkills = requiredSkills ?? new List<string>();
        }
    }
}
