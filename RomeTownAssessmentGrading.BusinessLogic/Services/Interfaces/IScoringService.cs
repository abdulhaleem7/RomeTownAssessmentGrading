using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RomeTownAssessmentGrading.BusinessLogic.Dtos;
using RomeTownAssessmentGrading.Domain.Models;

namespace RomeTownAssessmentGrading.BusinessLogic.Services.Interfaces
{
    public interface IScoringService
    {
        Task<ApiResponse<string>> CalculateScore(AssessmentRequestDto request);
    }
}
