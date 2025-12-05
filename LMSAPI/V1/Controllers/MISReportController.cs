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
    [Route("api/v1/MISReports")]
    public class MISReportController : Controller
    {
        [HttpGet("getLoanCollStateList")]
        public ActionResult<LoanCollectionResponse> Get([FromQuery]DateRequest dateRequest)
        {
            if (ModelState.IsValid)
            {
                MISReportManager misreportManager = new MISReportManager();
                return Ok(misreportManager.GetLoanCollStateList(dateRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getLoanCollBranchList")]
        public ActionResult<LoanCollectionResponse> Get([FromQuery]DateRequest dateRequest, int stateID)
        {
            if (ModelState.IsValid)
            {
                MISReportManager misreportManager = new MISReportManager();
                return Ok(misreportManager.GetLoanCollBranchList(dateRequest, stateID));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getLoanCollList")]
        public ActionResult<LoanCollectionResponse> Get([FromQuery]DateRequest dateRequest, int branchID, int optionId = 1)
        {
            if (ModelState.IsValid)
            {
                MISReportManager misreportManager = new MISReportManager();
                return Ok(misreportManager.GetLoanCollList(dateRequest, branchID));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}

