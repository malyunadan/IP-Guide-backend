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

        [HttpGet("{id}")]
        public ActionResult<IpRightsListDto> GetById(int id)
        {
            var result = _ipRightsService.GetById(id);

            if (result == null)
                return NotFound();

            return Ok(result);
        }

        [HttpGet("type/{type}")]
        public ActionResult<List<IpRightsListDto>> GetByType(string type)
        {
            var result = _ipRightsService.GetByType(type);

            if (!result.Any())
                return NotFound();

            return Ok(result);
        }
    }
}