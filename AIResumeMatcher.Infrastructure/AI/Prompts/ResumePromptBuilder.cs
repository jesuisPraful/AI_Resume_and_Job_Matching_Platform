namespace AIResumeMatcher.Infrastructure.AI.Prompts
{
    public static class ResumePromptBuilder
    {
        public static string Build(string resumeText)
        {
            return $"""
            You are an expert resume parser.
            Extract the following details.
            Return ONLY valid JSON.

            Fields:
            - candidateName (string)
            - yearsOfExperience (number)
            - skills (array of strings)

            Resume Text:
            {resumeText}
            """;
        }
    }
}
