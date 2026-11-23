using IP_Guide_backend.Model.TrademarkApplication;
using IP_Guide_backend.Services;
using IP_Guide_backend.Services.Interface;
using IP_Guide_backend.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace IP_Guide_backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ApplicantsController : ControllerBase
    {
        private readonly IApplicantService _service;

        public ApplicantsController(IApplicantService service)
        {
            _service = service;
        }

        [HttpGet]
        public ActionResult<List<Applicant>> GetAll()
        {
            return Ok(_service.GetAll());
        }

        [HttpGet("{id}")]
        public ActionResult<Applicant> GetById(int id)
        {
            var applicant = _service.GetById(id);

            if (applicant == null)
                return NotFound();

            return Ok(applicant);
        }

        [HttpPost]
        public ActionResult<Applicant> Create(Applicant applicant)
        {
            var created = _service.Create(applicant);

            return CreatedAtAction(
                nameof(GetById),
                new { id = created.Id },
                created
            );
        }
    }
}