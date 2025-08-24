using RomeTownAssessmentGrading.BusinessLogic.Dtos;
using RomeTownAssessmentGrading.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RomeTownAssessmentGrading.BusinessLogic.Services.Interfaces
{
    public interface IEmailService
    {
        Task SendAsync(string to, string subject, string body, CancellationToken cancellationToken = default);
        Task SendCandidateEmailAsync(Candidate candidate, List<TraitResultDto> traitResults);
        Task SendOrganizerEmailAsync(Candidate candidate, AssessmentSubmission assessmentSubmission, List<TraitScore> traitScores, List<Response> responses);
    }
}
