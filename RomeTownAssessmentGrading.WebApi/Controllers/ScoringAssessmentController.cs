using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RomeTownAssessmentGrading.BusinessLogic.Dtos;
using RomeTownAssessmentGrading.BusinessLogic.Services.Interfaces;

namespace RomeTownAssessmentGrading.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ScoringAssessmentController(IScoringService _scoringService) : ControllerBase
    {
        /// <summary>
        /// Calculates Big Five Personality trait scores for a candidate.
        /// </summary>
        /// <remarks>
        /// Sample request:
        /// 
        ///     POST /api/Assessment/calculate-score
        ///     {
        ///         "fullName": "John Doe",
        ///         "email": "john.doe@example.com",
        ///         "responses": {
        ///             "1": 4,
        ///             "2": 5,
        ///             "3": 3,
        ///             "4": 2,
        ///             "5": 5,
        ///             "6": 2,
        ///             "7": 4,
        ///             "8": 5,
        ///             "9": 1,
        ///             "10": 4,
        ///             "11": 5,
        ///             "12": 3,
        ///             "13": 4,
        ///             "14": 2,
        ///             "15": 5,
        ///             "16": 3,
        ///             "17": 4,
        ///             "18": 2,
        ///             "19": 1,
        ///             "20": 4
        ///         }
        ///     }
        /// 
        /// The <c>responses</c> object represents answers to the 20 personality statements:
        /// - The key (1–20) corresponds to the question number.
        /// - The value (1–5) represents the Likert scale choice:
        ///   * 1 = Strongly Disagree
        ///   * 2 = Disagree
        ///   * 3 = Neutral
        ///   * 4 = Agree
        ///   * 5 = Strongly Agree
        ///
        /// Example:
        ///   "1": 4 → For Question 1, the candidate selected "Agree".
        ///
        /// The service will:
        /// 1. Map responses to the appropriate Big Five traits.
        /// 2. Calculate raw and scaled scores.
        /// 3. Classify each trait as Low, Moderate, or High.
        /// 4. Return interpretations for each trait.
        /// </remarks>
        /// <param name="request">
        /// The candidate’s name, email, and dictionary of 20 question responses.
        /// </param>
        /// <returns>
        /// Calculated scores for each Big Five trait, along with classification and interpretation.
        /// </returns>
        /// <response code="200">Scores calculated successfully</response>
        /// <response code="400">Bad request – invalid input or scoring failure</response>
        [HttpPost("calculate-score")]
        public async Task<IActionResult> CalculateScore([FromBody] AssessmentRequestDto request)
        {
            var result = await _scoringService.CalculateScore(request);
            if (!result.Success)
            {
                return BadRequest(result);
            }
            return Ok(result);
        }


    }
}
