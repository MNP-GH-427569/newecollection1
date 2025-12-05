using LMSAPIGen.V1.Models.Request;
using LMSAPIGen.V1.Models.Response;
using LMSAPIGen.V1.Utilities;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPIGen.V1.Controllers
{
    [TokenValidator]
    [Route("api/v1/NocResend")]
    [ApiController]
    public class NocResendController : Controller
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();
        EncryptedResponse nwresponse = new EncryptedResponse();
        [HttpGet("GetLoanData")]
        public ActionResult<NocResendResponse> Get([FromQuery]NocResendRequest Request)
        {
            if (ModelState.IsValid)
            {
                string loanid = generalUtility.DecryptPassword(Request.LOAN_ID);
                string Uri = appConfiguration.BaseUrlGen + "v1/NocResend/GetLoanData?Loan_ID=" + loanid + "";
                //NocResendResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<NocResendResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("PostResendDetails")]
        public ActionResult<PostRecieveResponse> PostResendDetails([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/NocResend/PostResendDetails";
                //PostResendResponse response = generalUtility.InvokePostHttpClient<PostResendResponse, PostResendRequest>(Request, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }



    }
}
