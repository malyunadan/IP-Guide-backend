namespace IP_Guide_backend.Model
{
    public class Patent : IpRights
    {
        public string PatentNumber { get; set; }
        public DateTime ExpiryDate { get; set; }
    }
}