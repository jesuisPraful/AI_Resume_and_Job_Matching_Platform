namespace AIResumeMatcher.Infrastructure.AI.Prompts
{
    public static class JobPromptBuilder
    {
        public static string Build(string jobDescription)
        {
            return $"""
            You are an expert job description parser.
            Extract the following details.
            Return ONLY valid JSON.

            Fields:
            - roleTitle (string)
            - requiredExperience (number)
            - requiredSkills (array of strings)

            Job Description:
            {jobDescription}
            """;
        }
    }
}
