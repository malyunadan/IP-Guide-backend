using IP_Guide_backend.Model.TrademarkApplication;
using IP_Guide_backend.Services.Interface;
using Microsoft.AspNetCore.Mvc;

namespace IP_Guide_backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TrademarkApplicationsController : ControllerBase
    {
        private readonly ITrademarkApplicationService _service;

        public TrademarkApplicationsController(
            ITrademarkApplicationService service)
        {
            _service = service;
        }

        [HttpGet]
        public ActionResult<List<TrademarkApplication>> GetAll()
        {
            return Ok(_service.GetAll());
        }

        [HttpGet("{id}")]
        public ActionResult<TrademarkApplication> GetById(int id)
        {
            var application = _service.GetById(id);

            if (application == null)
                return NotFound();

            return Ok(application);
        }

        [HttpPost]
        public ActionResult<TrademarkApplication> Create(
            TrademarkApplication application)
        {
            var created = _service.Create(application);

            return CreatedAtAction(
                nameof(GetById),
                new { id = created.Id },
                created
            );
        }
    }
}