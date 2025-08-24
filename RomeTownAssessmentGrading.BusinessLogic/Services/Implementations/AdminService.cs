using Microsoft.EntityFrameworkCore;
using RomeTownAssessmentGrading.BusinessLogic.Dtos;
using RomeTownAssessmentGrading.BusinessLogic.Services.Interfaces;
using RomeTownAssessmentGrading.Infrastructure.MockData;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RomeTownAssessmentGrading.BusinessLogic.Services.Implementations
{
    public class AdminService(AppDbContext _appDbContext) : IAdminService
    {

        public async Task<ApiResponse<PaginationResponseDto<CandidateSubmissionDto>>> GetCandidateSubmissions(PaginationRequestDto request)
        {
            var query = _appDbContext.AssessmentSubmissions.AsQueryable();

            // Search by candidate name or email
            if (!string.IsNullOrWhiteSpace(request.Search))
            {
                query = query.Where(sub => sub.Candidate.FullName.Contains(request.Search) || sub.Candidate.Email.Contains(request.Search));
            }

            var totalCount = query.Count();

            var submissions = query
                .OrderByDescending(sub => sub.SubmittedAt)
                .Skip((request.PageNumber - 1) * request.PageSize)
                .Take(request.PageSize)
                .Select(sub => new CandidateSubmissionDto
                {
                    CandidateId = sub.CandidateId,
                    FullName = sub.Candidate.FullName,
                    Email = sub.Candidate.Email,
                    SubmittedAt = sub.SubmittedAt,
                    Responses = sub.Responses.Select(r => new CandidateResponseDto
                    {
                        QuestionNumber = r.Question.QuestionNumber,
                        QuestionText = r.Question.Text,
                        LikertValue = r.LikertValue
                    }).ToList(),
                    TraitScores = sub.TraitScores.Select(ts => new CandidateTraitScoreDto
                    {
                        TraitName = ts.TraitName,
                        Score = ts.Score,
                        Classification = ts.Classification,
                        Interpretation = ts.Interpretation
                    }).ToList()
                }).ToList();

            var response = new PaginationResponseDto<CandidateSubmissionDto>
            {
                Items = submissions,
                TotalCount = totalCount,
                PageNumber = request.PageNumber,
                PageSize = request.PageSize
            };

            return ApiResponse<PaginationResponseDto<CandidateSubmissionDto>>.Ok(response, "Candidate submissions retrieved successfully.");
        }

        public async Task<ApiResponse<List<QuestionDto>>> GetQuestions()
        {
            var questions =await _appDbContext.Questions
                .OrderBy(q => q.QuestionNumber)
                .Select(q => new QuestionDto
                {
                    Id = q.Id,
                    QuestionNumber = q.QuestionNumber,
                    Text = q.Text,
                    TraitCategory = q.TraitCategory.ToString()
                }).ToListAsync();

            return ApiResponse<List<QuestionDto>>.Ok(questions, "Questions retrieved successfully.");
        }

        public async Task<ApiResponse<AdminDashboardDto>> GetAdminDashboard()
        {
            var totalSubmissions = await _appDbContext.AssessmentSubmissions.CountAsync();
            var totalCandidates = await _appDbContext.Candidates.CountAsync();
            var totalQuestions = await _appDbContext.Questions.CountAsync();
            var lastSubmissionDate = await _appDbContext.AssessmentSubmissions
                .OrderByDescending(s => s.SubmittedAt)
                .Select(s => s.SubmittedAt)
                .FirstOrDefaultAsync();

            var dashboard = new AdminDashboardDto
            {
                TotalSubmissions = totalSubmissions,
                TotalCandidates = totalCandidates,
                TotalQuestions = totalQuestions,
                LastSubmissionDate = lastSubmissionDate
            };

            return ApiResponse<AdminDashboardDto>.Ok(dashboard, "Admin dashboard data retrieved successfully.");
        }
    }
}
