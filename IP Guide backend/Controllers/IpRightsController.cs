using IP_Guide_backend.DTO;
using IP_Guide_backend.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace IP_Guide_backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class IpRightsController : ControllerBase
    {
        private readonly IIpRightsService _ipRightsService;

        public IpRightsController(IIpRightsService ipRightsService)
        {
            _ipRightsService = ipRightsService;
        }

        [HttpGet]
        public ActionResult<List<IpRightsListDto>> GetAll()
        {
            var result = _ipRightsService.GetAll();

            return Ok(result);
        }
    }
}