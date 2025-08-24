using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RomeTownAssessmentGrading.Domain.Models
{
    public class Candidate
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string FullName { get; set; }
        public string Email { get; set; }
        public ICollection<AssessmentSubmission> AssesmentSubmissions { get; set; }
    }
}
