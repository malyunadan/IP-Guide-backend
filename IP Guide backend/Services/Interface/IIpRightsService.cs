using IP_Guide_backend.DTO;

namespace IP_Guide_backend.Services.Interfaces
{
    public interface IIpRightsService
    {
        List<IpRightsListDto> GetAll();
    }
}