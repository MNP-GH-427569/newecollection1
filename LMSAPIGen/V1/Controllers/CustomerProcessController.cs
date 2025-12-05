using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using LMSAPIGen.V1.Models.Response;

using LMSAPIGen.V1.Models.Request;
using LMSAPIGen.V1.Utilities;


namespace LMSAPIGen.V1.Controllers
{
    [TokenValidator]
    [Produces("application/json")]
    [Route("api/v1/CustomerProcess")]
    public class CustomerProcessController : Controller
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();
        EncryptedResponse nwresponse = new EncryptedResponse();
        [HttpPost]
        public ActionResult<CustomerProcessResponse> Post([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/CustomerProcess";
                //CustomerProcessResponse response = generalUtility.InvokePostHttpClient<CustomerProcessResponse, CustomerProcessRequest>(objRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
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
                string FromDate1 = generalUtility.DecryptPassword(objReq.FromDate);
                string ToDate1 = generalUtility.DecryptPassword(objReq.ToDate);
                string Type1 = generalUtility.DecryptPassword(objReq.Type);
                string Uri = appConfiguration.BaseUrlGen + "v1/CustomerProcess/BureauReport?FromDate=" + FromDate1 + "&ToDate=" + ToDate1 + "&Type=" + Type1;
                //BureauReportResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<BureauReportResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}
