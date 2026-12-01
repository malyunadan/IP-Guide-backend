namespace IP_Guide_backend.Model.TrademarkApplication
{
    public class TrademarkApplication
    {
        public int Id { get; set; }
        public int ApplicantId { get; set; }
        public string Status { get; set; } = "Under udarbejdelse";

        public string TrademarkName { get; set; } = string.Empty;

        public string TrademarkType { get; set; } = string.Empty;

        public string? ImagePath { get; set; }

        public Applicant Applicant { get; set; } = null;

        public List<ApplicationClass> ApplicationClasses { get; set; } = new List<ApplicationClass>();
    }
}