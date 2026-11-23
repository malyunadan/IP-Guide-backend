using IP_Guide_backend.Model.TrademarkApplication;
namespace IP_Guide_backend.Services.Interface
{
    public interface IApplicantService
    {
        List<Applicant> GetAll();
        Applicant? GetById(int id);
        Applicant Create(Applicant applicant);
    }
}



