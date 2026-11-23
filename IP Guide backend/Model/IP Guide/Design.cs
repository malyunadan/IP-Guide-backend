namespace IP_Guide_backend.Model
{
    public class Design : IpRights
    {
        public string DesignNumber { get; set; }
        public string ProductType { get; set; }
        public DateTime ExpiryDate { get; set; }
    }
}