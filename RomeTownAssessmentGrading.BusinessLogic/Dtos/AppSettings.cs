namespace RomeTownAssessmentGrading.BusinessLogic.Dtos
{
    public class AppSettings
    {
       public EmailSettings EmailSettings { get; set; }
       public string OrganizerEmail { get; set; }
    }
    public class EmailSettings
    {
        public string SmtpPass { get; set; }
        public string SmtpUser { get; set; }
        public string SmtpPort { get; set; }
        public string SmtpHost { get; set; }
        public string From { get; set; }
    }
}
