using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RomeTownAssessmentGrading.Domain.Models
{
    public class AssessmentSubmission
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string CandidateId { get; set; }
        public Candidate Candidate { get; set; }
        public DateTime SubmittedAt { get; set; }
        public ICollection<Response> Responses { get; set; }
        public ICollection<TraitScore> TraitScores { get; set; }
    }
}
