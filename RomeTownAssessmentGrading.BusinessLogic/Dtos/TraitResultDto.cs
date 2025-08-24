using System.Net.Mail;

namespace RomeTownAssessmentGrading.BusinessLogic.Dtos
{
    public class TraitResultDto
    {
        public string Trait { get; set; }
        public string TraitCategory { get; set; }
        public int Score { get; set; }
        public string Classification { get; set; }
        public string Interpretation { get; set; }
    }

   
}
