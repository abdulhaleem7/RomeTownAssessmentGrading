using RomeTownAssessmentGrading.Domain.Enums;

namespace RomeTownAssessmentGrading.Domain.Models
{
    public class Question
    {
        public string Id { get; set; } // Removed default value assignment
        public int QuestionNumber { get; set; }
        public string Text { get; set; }
        public TraitCategory TraitCategory { get; set; }
    }
}
