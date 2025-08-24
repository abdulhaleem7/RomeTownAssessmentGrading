using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RomeTownAssessmentGrading.BusinessLogic.Dtos
{
    public class AssessmentRequestDto
    {
        [Required]
        public string FullName { get; set; }
        [Required]
        public string Email { get; set; }
        [Required]
        public Dictionary<int, int> Responses { get; set; }
    }
}
