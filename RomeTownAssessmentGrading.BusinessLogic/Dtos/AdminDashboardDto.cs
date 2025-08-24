using System;

namespace RomeTownAssessmentGrading.BusinessLogic.Dtos
{
    public class AdminDashboardDto
    {
        public int TotalSubmissions { get; set; }
        public int TotalCandidates { get; set; }
        public int TotalQuestions { get; set; }
        public DateTime LastSubmissionDate { get; set; }
    }
}
