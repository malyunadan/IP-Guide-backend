using IP_Guide_backend.Model.TrademarkApplication;
using IP_Guide_backend.Services.Interface;

namespace IP_Guide_backend.Services
{
    public class TrademarkApplicationService : ITrademarkApplicationService
    {
        private readonly List<TrademarkApplication> _applications = new();
        private int _nextId = 1;

        public List<TrademarkApplication> GetAll()
        {
            return _applications;
        }

        public TrademarkApplication? GetById(int id)
        {
            return _applications.FirstOrDefault(a => a.Id == id);
        }

        public TrademarkApplication Create(TrademarkApplication application)
        {
            application.Id = _nextId++;
            application.Status = "Under udarbejdelse";

            _applications.Add(application);

            return application;
        }
    }
}

