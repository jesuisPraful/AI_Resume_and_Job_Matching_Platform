using AIResumeMatcher.API.Model;
using AIResumeMatcher.API.Models;
using AIResumeMatcher.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AIResumeMatcher.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MatchController : ControllerBase
    {
        private readonly IResumeAnalyzer _resumeAnalyzer;
        private readonly IJobAnalyzer _jobAnalyzer;
        private readonly IMatchScoringService _matchScoringService;

        public MatchController(
            IResumeAnalyzer resumeAnalyzer,
            IJobAnalyzer jobAnalyzer,
            IMatchScoringService matchScoringService)
        {
            _resumeAnalyzer = resumeAnalyzer;
            _jobAnalyzer = jobAnalyzer;
            _matchScoringService = matchScoringService;
        }

        [HttpPost]
        public async Task<ActionResult<MatchResponse>> MatchResumeWithJob(
            [FromBody] MatchRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // AI analysis
            var resume = await _resumeAnalyzer.AnalyzeAsync(request.ResumeText);
            var job = await _jobAnalyzer.AnalyzeAsync(request.JobDescriptionText);

            // Scoring
            var result = _matchScoringService.CalculateMatch(resume, job);

            // Response
            var response = new MatchResponse
            {
                MatchScore = result.MatchScore,
                MissingSkills = result.MissingSkills,
                Summary = result.Summary
            };

            return Ok(response);
        }
    }
}

