namespace RomeTownAssessmentGrading.BusinessLogic.Dtos
{
    public class AssessmentResultDto
    {
        public string Candidate { get; set; }
        public string Email { get; set; }
        public List<TraitResultDto> Results { get; set; }
    }
}
