using System.Text;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RomeTownAssessmentGrading.BusinessLogic.Dtos;
using RomeTownAssessmentGrading.BusinessLogic.Services.Implementations;
using RomeTownAssessmentGrading.BusinessLogic.Services.Interfaces;

namespace RomeTownAssessmentGrading.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AdminController(IAdminService _adminService) : ControllerBase
    {
        /// <summary>
        /// Retrieves a paginated list of candidate submissions.
        /// </summary>
        /// <remarks>
        /// Sample request:
        /// 
        ///     GET /api/Assessment/GetCandidateSubmissions?pageNumber=1&pageSize=10&search=John
        /// 
        /// Query Parameters:
        /// - <c>pageNumber</c>: The page number to retrieve (default: 1).
        /// - <c>pageSize</c>: The number of records per page (default: 10).
        /// - <c>search</c>: Optional search keyword (e.g., candidate name or email).
        /// 
        /// Example usage:
        /// 
        ///     GET /api/Assessment/GetCandidateSubmissions?pageNumber=2&pageSize=5
        /// 
        /// </remarks>
        /// <param name="request">
        /// Pagination and search parameters for filtering candidate submissions.
        /// </param>
        /// <returns>
        /// A paginated list of candidate submissions wrapped in a <see cref="PaginationResponseDto{T}"/>.
        /// </returns>
        /// <response code="200">Returns the paginated list of submissions</response>
        /// <response code="400">Bad request – invalid input or failed to fetch submissions</response>
        [HttpGet("GetCandidateSubmissions")]
        public async Task<IActionResult> GetCandidateSubmissions([FromQuery] PaginationRequestDto request)
        {
            var result = await _adminService.GetCandidateSubmissions(request);
            if (!result.Success)
            {
                return BadRequest(result);
            }
            return Ok(result);
        }

        /// <summary>
        /// Retrieves the list of assessment questions.
        /// </summary>
        /// <remarks>
        /// Sample request:
        ///
        ///     GET /api/Assessment/GetQuestions
        ///
        /// </remarks>
        /// <returns>
        /// A list of assessment questions.
        /// </returns>
        /// <response code="200">Returns the list of questions</response>
        [HttpGet("GetQuestions")]
        public async Task<IActionResult> GetQuestions()
        {
            var result = await _adminService.GetQuestions();
            if (!result.Success)
            {
                return BadRequest(result);
            }
            return Ok(result);
        }

        /// <summary>
        /// Retrieves admin dashboard summary metrics.
        /// </summary>
        /// <remarks>
        /// Sample request:
        ///
        ///     GET /api/Assessment/GetAdminDashboard
        ///
        /// </remarks>
        /// <returns>
        /// Dashboard summary metrics.
        /// </returns>
        /// <response code="200">Returns dashboard summary</response>
        [HttpGet("GetAdminDashboard")]
        public async Task<IActionResult> GetAdminDashboard()
        {
            var result = await _adminService.GetAdminDashboard();
            if (!result.Success)
            {
                return BadRequest(result);
            }
            return Ok(result);
        }

        /// <summary>
        /// Exports filtered candidate submissions as CSV.
        /// </summary>
        /// <remarks>
        /// Sample request:
        ///
        ///     GET /api/Assessment/ExportCandidateSubmissionsCsv?pageNumber=1&pageSize=10&search=John
        /// </remarks>
        /// <param name="request">Pagination and search parameters for filtering candidate submissions.</param>
        /// <returns>CSV file of filtered candidate submissions.</returns>
        [HttpGet("ExportCandidateSubmissionsCsv")]
        public async Task<IActionResult> ExportCandidateSubmissionsCsv([FromQuery] PaginationRequestDto request)
        {
            var result = await _adminService.GetCandidateSubmissions(request);
            if (!result.Success || result.Data == null)
            {
                return BadRequest(result);
            }
            var submissions = result.Data.Items;
            var sb = new StringBuilder();
            sb.AppendLine("CandidateId,FullName,Email,SubmittedAt,TraitName,TraitScore,TraitClassification,TraitInterpretation,QuestionNumber,QuestionText,LikertValue");
            foreach (var sub in submissions)
            {
                foreach (var trait in sub.TraitScores)
                {
                    foreach (var resp in sub.Responses)
                    {
                        sb.AppendLine($"{sub.CandidateId},\"{sub.FullName}\",{sub.Email},{sub.SubmittedAt:yyyy-MM-dd HH:mm},\"{trait.TraitName}\",{trait.Score},\"{trait.Classification}\",\"{trait.Interpretation}\",{resp.QuestionNumber},\"{resp.QuestionText}\",{resp.LikertValue}");
                    }
                }
            }
            var bytes = Encoding.UTF8.GetBytes(sb.ToString());
            return File(bytes, "text/csv", "CandidateSubmissions.csv");
        }
    }
}
