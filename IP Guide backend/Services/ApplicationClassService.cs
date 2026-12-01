using IP_Guide_backend.Services.Interface;
using IP_Guide_backend.Model.TrademarkApplication;

namespace IP_Guide_backend.Services
{
    public class ApplicationClassService : IApplicationClassService
    {
        private readonly List<ApplicationClass> _classes = new()
    {
        new ApplicationClass
        {
            Id = 1,
            ClassNumber = 9,
            Description = "Elektroniske produkter og software."
        },
        new ApplicationClass
        {
            Id = 2,
            ClassNumber = 25,
            Description = "Beklædningsgenstande, fodtøj og hovedbeklædning."
        },
        new ApplicationClass
        {
            Id = 3,
            ClassNumber = 35,
            Description = "Reklame og forretningsmæssig administration."
        }
    };

        public List<ApplicationClass> GetAll()
        {
            return _classes;
        }

        public ApplicationClass? GetById(int id)
        {
            return _classes.FirstOrDefault(c => c.Id == id);
        }

        public ApplicationClass? GetByClassNumber(int classNumber)
        {
            return _classes.FirstOrDefault(c => c.ClassNumber == classNumber);
        }
    }
}