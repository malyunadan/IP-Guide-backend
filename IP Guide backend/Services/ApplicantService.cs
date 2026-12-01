using IP_Guide_backend.Model.TrademarkApplication;
using IP_Guide_backend.Services.Interface;

namespace IP_Guide_backend.Services
{
    public class ApplicantService : IApplicantService
    {
        private readonly List<Applicant> _applicants = new();
        private int _nextId = 1;

        public List<Applicant> GetAll()
        {
            return _applicants;
        }

        public Applicant? GetById(int id)
        {
            return _applicants.FirstOrDefault(a => a.Id == id);
        }

        public Applicant Create(Applicant applicant)
        {
            applicant.Id = _nextId++;
            _applicants.Add(applicant);

            return applicant;
        }
        public Applicant? Update(Applicant applicant)
        {
            var existingApplicant = _applicants
                .FirstOrDefault(a => a.Id == applicant.Id);

            if (existingApplicant == null)
                return null;

            existingApplicant.Name = applicant.Name;
            existingApplicant.Email = applicant.Email;
            existingApplicant.Address = applicant.Address;

            return existingApplicant;
        }
        public bool Delete(int id)
        {
            var applicant = _applicants.FirstOrDefault(a => a.Id == id);
            if (applicant != null)
            {
                _applicants.Remove(applicant);
                return true;
            }
            return false;
        }
    }
}