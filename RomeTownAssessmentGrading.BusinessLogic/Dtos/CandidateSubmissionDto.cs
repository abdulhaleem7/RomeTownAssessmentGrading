using System;
using System.Collections.Generic;

namespace RomeTownAssessmentGrading.BusinessLogic.Dtos
{
    public class CandidateSubmissionDto
    {
        public string CandidateId { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public DateTime SubmittedAt { get; set; }
        public List<CandidateResponseDto> Responses { get; set; }
        public List<CandidateTraitScoreDto> TraitScores { get; set; }
    }

    public class CandidateResponseDto
    {
        public int QuestionNumber { get; set; }
        public string QuestionText { get; set; }
        public int LikertValue { get; set; }
    }

    public class CandidateTraitScoreDto
    {
        public string TraitName { get; set; }
        public int Score { get; set; }
        public string Classification { get; set; }
        public string Interpretation { get; set; }
    }
}
