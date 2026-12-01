namespace IP_Guide_backend.Model.TrademarkApplication
{
    public class SelectedApplicationClass
    {
        public int TrademarkApplicationId { get; set; }
        public int ApplicationClassId { get; set; }
    }
}

//the junction table many to many relationship between TrademarkApplication and ApplicationClass