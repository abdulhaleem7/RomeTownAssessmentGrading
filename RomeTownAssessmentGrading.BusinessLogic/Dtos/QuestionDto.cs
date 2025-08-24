using System.Collections.Generic;

namespace RomeTownAssessmentGrading.BusinessLogic.Dtos
{
    public class QuestionDto
    {
        public string Id { get; set; }
        public int QuestionNumber { get; set; }
        public string Text { get; set; }
        public string TraitCategory { get; set; }
    }
}
