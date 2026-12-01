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
            return _applications.ToList();
        }

        public TrademarkApplication? GetById(int id)
        {
            return _applications.FirstOrDefault(a => a.Id == id);
        }

        public List<TrademarkApplication> GetByApplicantId(int applicantId)
        {
            return _applications
                .Where(a => a.ApplicantId == applicantId)
                .ToList();
        }

        public TrademarkApplication Create(TrademarkApplication application)
        {
            application.Id = _nextId++;
            application.Status = "Under udarbejdelse";

            _applications.Add(application);

            return application;
        }

        public TrademarkApplication? Update(TrademarkApplication application)
        {
            var existing = GetById(application.Id);

            if (existing == null)
                return null;

            existing.TrademarkName = application.TrademarkName;
            existing.TrademarkType = application.TrademarkType;
            existing.ImagePath = application.ImagePath;

            return existing;
        }

        public TrademarkApplication? SaveDraft(int id)
        {
            var application = GetById(id);

            if (application == null)
                return null;

            application.Status = "Under udarbejdelse";

            return application;
        }

        public bool UpdateStatus(int id, string status)
        {
            var application = GetById(id);

            if (application == null)
                return false;

            application.Status = status;

            return true;
        }

        public bool Delete(int id)
        {
            var application = GetById(id);

            if (application == null)
                return false;

            _applications.Remove(application);

            return true;
        }

        public bool ValidateApplication(int id)
        {
            var application = GetById(id);

            if (application == null)
                return false;

            return !string.IsNullOrWhiteSpace(application.TrademarkName)
                && !string.IsNullOrWhiteSpace(application.TrademarkType)
                && application.ApplicantId > 0
                && application.ApplicationClasses.Any();
        }
    }
}
