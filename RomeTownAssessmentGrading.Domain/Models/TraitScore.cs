using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RomeTownAssessmentGrading.Domain.Models
{
    public class TraitScore
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string TraitName { get; set; } 
        public int Score { get; set; } // 0–40 after scaling
        public string Classification { get; set; } // Low/Moderate/High
        public string Interpretation { get; set; }
        public string AssessmentSubmissionId { get; set; }
        public AssessmentSubmission AssessmentSubmission { get; set; }
    }
}
