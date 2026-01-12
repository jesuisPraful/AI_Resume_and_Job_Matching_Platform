using AIResumeMatcher.Application.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AIResumeMatcher.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ResumeController : ControllerBase
    {
        private readonly IResumeAnalyzer _resumeAnalyzer;

        public ResumeController(IResumeAnalyzer resumeAnalyzer)
        {
            _resumeAnalyzer = resumeAnalyzer;
        }

        [HttpPost("analyze")]
        public async Task<IActionResult> AnalyzeResume([FromBody] string resumeText)
        {
            if (string.IsNullOrWhiteSpace(resumeText))
                return BadRequest("Resume text is required.");

            var resume = await _resumeAnalyzer.AnalyzeAsync(resumeText);

            return Ok(resume);

        }
    }
}
