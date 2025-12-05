using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using LMSAPI.V1.BLL;
using LMSAPI.V1.Models.Response;
using LMSAPI.V1.Models.Properties;
using LMSAPI.V1.Models.Request;

namespace LMSAPI.V1.Controllers
{
    [Route("api/v1/LoanApplicantsAdd")]
    [ApiController]
    public class LoanApplicantsAddController : ControllerBase
    {
        [HttpGet]
        public ActionResult<LoanApplicantsAddResponse> Get([FromQuery]LoanDetailsRequest loanaddRequest)
        {
            if (ModelState.IsValid)
            {
                LoanApplicantsAddManager loanapplicManager = new LoanApplicantsAddManager();
                return Ok(loanapplicManager.GetLoanDetails(loanaddRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost]
        public ActionResult<LoanApplicantsAddResponse> Post([FromBody]LoanApplicantsAddRequest loanRequest)
        {
            if (ModelState.IsValid)
            {
                LoanApplicantsAddManager loanappManager = new LoanApplicantsAddManager();
                return Ok(loanappManager.AddLoanApplicantDetails(loanRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}