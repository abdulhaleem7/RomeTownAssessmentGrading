using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RomeTownAssessmentGrading.Domain.Models
{
    public class Response
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string QuestionId { get; set; }
        public Question Question { get; set; }
        public string QuestionAndLikertValue { get; set; }
        public int LikertValue { get; set; } 
        public string AssessmentSubmissionId { get; set; }
        public AssessmentSubmission AssessmentSubmission { get; set; }
    }
}
