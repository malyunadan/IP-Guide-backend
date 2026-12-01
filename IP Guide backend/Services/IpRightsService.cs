using IP_Guide_backend.DTO;
using IP_Guide_backend.Model;
using IP_Guide_backend.Services.Interfaces;

namespace IP_Guide_backend.Services
{
    public class IpRightsService : IIpRightsService
    {
        private readonly List<IpRights> _ipRights = new()
        {
            new Patent
            {
                Id = 1,
                Name = "Patent",
                Description = "Beskyttelse af tekniske opfindelser.",
                GuideText = "Et patent beskytter en ny teknisk opfindelse."
            },

            new Trademark
            {
                Id = 2,
                Name = "Varemærke",
                Description = "Beskyttelse af kendetegn.",
                GuideText = "Et varemærke kan eksempelvis være et navn eller logo."
            },

            new Design
            {
                Id = 3,
                Name = "Design",
                Description = "Beskyttelse af et produkts udseende.",
                GuideText = "Et design beskytter et produkts udseende."
            }
        };

        public List<IpRightsListDto> GetAll()
        {
            return _ipRights.Select(MapToDto).ToList();
        }

        public IpRightsListDto? GetById(int id)
        {
            var ip = _ipRights.FirstOrDefault(x => x.Id == id);

            return ip == null ? null : MapToDto(ip);
        }

        public List<IpRightsListDto> GetByType(string type)
        {
            return _ipRights
                .Where(ip => ip.GetType().Name.Equals(
                    type, StringComparison.OrdinalIgnoreCase))
                .Select(MapToDto)
                .ToList();
        }

        private static IpRightsListDto MapToDto(IpRights ip)
        {
            return new IpRightsListDto
            {
                Id = ip.Id,
                Name = ip.Name,
                Description = ip.Description,
                GuideText = ip.GuideText
            };
        }
    }
}