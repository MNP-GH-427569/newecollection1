 using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using LMSAPI.V1.BLL;
using LMSAPI.V1.Models.Response;
using LMSAPI.V1.Models.Properties;
using LMSAPI.V1.Models.Request;

namespace LMSAPI.V1.Controllers
{
    [Produces("application/json")]
    [Route("api/v1/LoanClassification")]
    public class LoanClassificationController : Controller
    {
        [HttpGet]
        public ActionResult<LoanClassificationResponse> Get(int flag, [FromQuery]GeneralRequest generalRequest)
        {
            if (ModelState.IsValid)
            {
                LoanClassificationManager loanClassificationManager = new LoanClassificationManager();
                return Ok(loanClassificationManager.GetLoanClassificationDetails(flag, generalRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost]
        public ActionResult<LoanClassificationResponse> Post([FromBody]LoanClassificationRequest loanClassificationRequest)
        {
            if (ModelState.IsValid)
            {
                LoanClassificationManager loanClassificationManager = new LoanClassificationManager();
                return Ok(loanClassificationManager.AddLoanClassification(loanClassificationRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("UpdateLoanClassification")]
        public ActionResult<LoanClassificationResponse> Put([FromBody]LoanClassificationRequest loanClassificationRequest)
        {
            if (ModelState.IsValid)
            {
                LoanClassificationManager loanClassificationManager = new LoanClassificationManager();
                return Ok(loanClassificationManager.UpdateLoanClassification(loanClassificationRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("DeleteLoanClassification")]
        public ActionResult<LoanClassificationResponse> Patch([FromBody]LoanClassificationRequest loanClassificationRequest)
        {
            if (ModelState.IsValid)
            {
                LoanClassificationManager loanClassificationManager = new LoanClassificationManager();
                return Ok(loanClassificationManager.DeleteLoanClassification(loanClassificationRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}
