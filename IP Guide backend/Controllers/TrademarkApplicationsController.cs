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

        [HttpGet("applicant/{applicantId}")]
        public ActionResult<List<TrademarkApplication>> GetByApplicantId(
            int applicantId)
        {
            return Ok(_service.GetByApplicantId(applicantId));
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

        [HttpPut("{id}")]
        public ActionResult<TrademarkApplication> Update(
            int id, TrademarkApplication application)
        {
            if (id != application.Id)
                return BadRequest("ID matcher ikke ansøgningen.");

            var updated = _service.Update(application);

            if (updated == null)
                return NotFound();

            return Ok(updated);
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var deleted = _service.Delete(id);

            if (!deleted)
                return NotFound();

            return NoContent();
        }

        [HttpPut("{id}/save-draft")]
        public ActionResult<TrademarkApplication> SaveDraft(int id)
        {
            var application = _service.SaveDraft(id);

            if (application == null)
                return NotFound();

            return Ok(application);
        }

        [HttpPut("{id}/status")]
        public IActionResult UpdateStatus(int id, [FromBody] string status)
        {
            var updated = _service.UpdateStatus(id, status);

            if (!updated)
                return NotFound();

            return NoContent();
        }

        [HttpGet("{id}/validate")]
        public ActionResult<bool> ValidateApplication(int id)
        {
            var isValid = _service.ValidateApplication(id);

            if (_service.GetById(id) == null)
                return NotFound();

            return Ok(isValid);
        }
    }
}