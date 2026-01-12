using AIResumeMatcher.Application.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AIResumeMatcher.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class JobController : ControllerBase
    {
        private readonly IJobAnalyzer _jobAnalyzer;

        public JobController(IJobAnalyzer jobAnalyzer)
        {
            _jobAnalyzer = jobAnalyzer;
        }

        [HttpPost("analyze")]
        public async Task<IActionResult> AnalyzeJob(string jobDescriptionText)
        {
            if (string.IsNullOrWhiteSpace(jobDescriptionText))
                return BadRequest("Job description is required.");

            var job = await _jobAnalyzer.AnalyzeAsync(jobDescriptionText);

            return Ok(job);
        }
    }
}
