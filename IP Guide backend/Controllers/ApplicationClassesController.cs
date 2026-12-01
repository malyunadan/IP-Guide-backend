
using IP_Guide_backend.Model.TrademarkApplication;
using IP_Guide_backend.Services.Interface;
using Microsoft.AspNetCore.Mvc;

namespace IP_Guide_backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ApplicationClassesController : ControllerBase
    {
        private readonly IApplicationClassService _service;

        public ApplicationClassesController(IApplicationClassService service)
        {
            _service = service;
        }

        [HttpGet]
        public ActionResult<List<ApplicationClass>> GetAll()
        {
            return Ok(_service.GetAll());
        }

        [HttpGet("{id}")]
        public ActionResult<ApplicationClass> GetById(int id)
        {
            var applicationClass = _service.GetById(id);

            if (applicationClass == null)
                return NotFound();

            return Ok(applicationClass);
        }
        [HttpGet("number/{classNumber}")]
        public ActionResult<ApplicationClass> GetByClassNumber(int classNumber)
        {
            var applicationClass = _service.GetByClassNumber(classNumber);

            if (applicationClass == null)
                return NotFound();

            return Ok(applicationClass);
        }
    }
}
