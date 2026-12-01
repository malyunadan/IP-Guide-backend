using IP_Guide_backend.Model.TrademarkApplication;
namespace IP_Guide_backend.Services.Interface
{
    public interface IApplicantService
    {
        List<Applicant> GetAll();

        Applicant? GetById(int id);

        Applicant Create(Applicant applicant);

        Applicant? Update(Applicant applicant);

        bool Delete(int id);
    }
}


