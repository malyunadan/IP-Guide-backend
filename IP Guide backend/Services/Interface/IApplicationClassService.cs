using IP_Guide_backend.Model.TrademarkApplication;

namespace IP_Guide_backend.Services.Interface
{
    public interface IApplicationClassService
    {
        List<ApplicationClass> GetAll();

        ApplicationClass? GetById(int id);

        ApplicationClass? GetByClassNumber(int classNumber);
    }
}