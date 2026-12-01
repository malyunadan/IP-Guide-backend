using IP_Guide_backend.Model.TrademarkApplication;

namespace IP_Guide_backend.Services.Interface
{
    public interface ITrademarkApplicationService
    {
        List<TrademarkApplication> GetAll();

        TrademarkApplication? GetById(int id);

        List<TrademarkApplication> GetByApplicantId(int applicantId);

        TrademarkApplication Create(TrademarkApplication application);

        TrademarkApplication? Update(TrademarkApplication application);

        TrademarkApplication? SaveDraft(int id);

        bool UpdateStatus(int id, string status);

        bool Delete(int id);

        bool ValidateApplication(int id);
    }
}