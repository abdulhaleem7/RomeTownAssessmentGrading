using Microsoft.EntityFrameworkCore;
using RomeTownAssessmentGrading.BusinessLogic.Dtos;
using RomeTownAssessmentGrading.BusinessLogic.Services.Interfaces;
using RomeTownAssessmentGrading.Domain.Enums;
using RomeTownAssessmentGrading.Domain.Models;
using RomeTownAssessmentGrading.Infrastructure.MockData;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RomeTownAssessmentGrading.BusinessLogic.Services.Implementations
{
    public class ScoringService(AppDbContext appDbContext, IEmailService emailService) : IScoringService
    {
        private readonly AppDbContext _appDbContext = appDbContext;
        private readonly IEmailService _emailService = emailService;

        public async Task<ApiResponse<string>> CalculateScore(AssessmentRequestDto request)
        {
            var candidate = new Candidate
            {
                Id = Guid.NewGuid().ToString(),
                FullName = request.FullName,
                Email = request.Email
            };
            await _appDbContext.Candidates.AddAsync(candidate);
            var assessmentSubmission = new AssessmentSubmission
            {
                Id = Guid.NewGuid().ToString(),
                CandidateId = candidate.Id,
                Candidate = candidate,
                SubmittedAt = DateTime.UtcNow,
                Responses = new List<Response>(),
                TraitScores = new List<TraitScore>()
            };
            await _appDbContext.AssessmentSubmissions.AddAsync(assessmentSubmission);
            Dictionary<TraitCategory, int> keyValuePairs = new Dictionary<TraitCategory, int>();
            var responseList = new List<Response>();
            foreach (var question in request.Responses)
            {
                var dbQuestion = await _appDbContext.Questions.FirstOrDefaultAsync(q => q.QuestionNumber == question.Key);
                if (dbQuestion == null)
                {
                    return ApiResponse<string>.BadRequest($"Question with ID {question.Key} not found.");
                }
                var questionResponse = new Response
                {
                    Id = Guid.NewGuid().ToString(),
                    QuestionId = dbQuestion.Id,
                    Question = dbQuestion,
                    QuestionAndLikertValue = $"Q {dbQuestion.QuestionNumber} : {question.Value}",
                    LikertValue = question.Value,
                    AssessmentSubmission = assessmentSubmission,
                    AssessmentSubmissionId = assessmentSubmission.Id
                };
                await _appDbContext.Responses.AddAsync(questionResponse);
                responseList.Add(questionResponse);

                if (keyValuePairs.ContainsKey(dbQuestion.TraitCategory))
                {
                    keyValuePairs[dbQuestion.TraitCategory] += question.Value;
                }
                else
                {
                    keyValuePairs[dbQuestion.TraitCategory] = question.Value;
                }
            }

            var traitResults = new List<TraitResultDto>();
            var traitScoreEntries = new List<TraitScore>();
            foreach (var traitScore in keyValuePairs)
            {
                int scaledScore = traitScore.Value * 2; // scale to 0-40
                var traitResult = GetInterpretation(traitScore.Key, scaledScore);
                var traitScoreEntry = new TraitScore
                {
                    Id = Guid.NewGuid().ToString(),
                    Score = scaledScore,
                    TraitName = traitResult.TraitCategory,
                    Classification = traitResult.Classification,
                    Interpretation = traitResult.Interpretation,
                    AssessmentSubmission = assessmentSubmission,
                    AssessmentSubmissionId = assessmentSubmission.Id
                };
                await _appDbContext.TraitScores.AddAsync(traitScoreEntry);
                traitResults.Add(traitResult);
                traitScoreEntries.Add(traitScoreEntry);
            }

            await _appDbContext.SaveChangesAsync();

            // Send candidate mail (extracted to method)
            await _emailService.SendCandidateEmailAsync(candidate, traitResults);

            // Send IT organizer mail
            await _emailService.SendOrganizerEmailAsync(candidate, assessmentSubmission, traitScoreEntries, responseList);

            return ApiResponse<string>.Ok("Assessment submitted, scored, and results emailed to candidate and IT organizer.");
        }

        private TraitResultDto GetInterpretation(TraitCategory traitCategory, int scaledScore)
        {
            if (scaledScore <= 20)
            {
                var lowTraitDetails = _appDbContext.TraitScoreSummaries
                .FirstOrDefault(ts => ts.TraitCategory == traitCategory && ts.Classification == ClassificationType.Low);
                return new TraitResultDto
                {
                    Trait = traitCategory.ToString(),
                    Score = scaledScore,
                    Classification = lowTraitDetails.Classification.ToString(),
                    Interpretation = lowTraitDetails.Summary,
                    TraitCategory = lowTraitDetails.TraitCategory.ToString()
                };
            }
            else if (scaledScore > 20 && scaledScore <= 30)
            {
                var moderateTraitDetails = _appDbContext.TraitScoreSummaries
                .FirstOrDefault(ts => ts.TraitCategory == traitCategory && ts.Classification == ClassificationType.Moderate);
                return new TraitResultDto
                {
                    Trait = traitCategory.ToString(),
                    Score = scaledScore,
                    Classification = moderateTraitDetails.Classification.ToString(),
                    Interpretation = moderateTraitDetails.Summary,
                    TraitCategory = moderateTraitDetails.TraitCategory.ToString()
                };
            }
            else
            {
                var highTraitDetails = _appDbContext.TraitScoreSummaries
                .FirstOrDefault(ts => ts.TraitCategory == traitCategory && ts.Classification == ClassificationType.High);
                return new TraitResultDto
                {
                    Trait = traitCategory.ToString(),
                    Score = scaledScore,
                    Classification = highTraitDetails.Classification.ToString(),
                    Interpretation = highTraitDetails.Summary,
                    TraitCategory = highTraitDetails.TraitCategory.ToString()
                };
            }
        }
    }
}
