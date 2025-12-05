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
    [Route("api/v1/CustomerProcess")]
    public class CustomerProcessController : Controller
    {
        [HttpPost]
        public ActionResult<CustomerProcessResponse> Post([FromBody]CustomerProcessRequest objRequest)
        {
            if (ModelState.IsValid)
            {
                CustomerProcessManager objCustManager = new CustomerProcessManager();
                return Ok(objCustManager.CustomerProcess(objRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("BureauReport")]
        public ActionResult<BureauReportResponse> Get([FromQuery]BureauReportRequest objReq)
        {
            if (ModelState.IsValid)
            {
                CustomerProcessManager objCustManager = new CustomerProcessManager();
                return Ok(objCustManager.BureauReport(objReq));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}
