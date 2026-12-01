namespace IP_Guide_backend.Model
{
    public abstract class IpRights
    {
        public int Id { get; set; }
        public int TrademarkApplicationId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string GuideText { get; set; }


        public string Owner { get; set; }


    }
}