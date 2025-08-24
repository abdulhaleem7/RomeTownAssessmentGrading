using RomeTownAssessmentGrading.BusinessLogic.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RomeTownAssessmentGrading.BusinessLogic.Services.Interfaces
{
    public interface IAdminService
    {
        Task<ApiResponse<PaginationResponseDto<CandidateSubmissionDto>>> GetCandidateSubmissions(PaginationRequestDto request);
        Task<ApiResponse<List<QuestionDto>>> GetQuestions();
        Task<ApiResponse<AdminDashboardDto>> GetAdminDashboard();
    }
}
