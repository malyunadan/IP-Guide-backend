using IP_Guide_backend.Model.TrademarkApplication;

namespace IP_Guide_backend.Services.Interface
{
    public interface ITrademarkApplicationService
    {
        List<TrademarkApplication> GetAll();
        TrademarkApplication? GetById(int id);
        TrademarkApplication Create(TrademarkApplication application);
    }
}
