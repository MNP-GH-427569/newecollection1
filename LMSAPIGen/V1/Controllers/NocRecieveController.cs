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
    [Route("api/v1/NocRecieve")]
    [ApiController]
    public class NocRecieveController : Controller
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();
        EncryptedResponse nwresponse = new EncryptedResponse();
        [HttpGet("GetLoanDetails")]
        public ActionResult<NocRecieveResponse> GetLoanDetails([FromQuery]NocRecieveRequest Request)
        {
            if (ModelState.IsValid)
            {
                string loanid = generalUtility.DecryptPassword(Request.LOAN_ID);
                string Uri = appConfiguration.BaseUrlGen + "v1/NocRecieve/GetLoanDetails?Loan_ID=" + loanid + "";
                //NocRecieveResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<NocRecieveResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("PostRecieveDetails")]
        public ActionResult<PostRecieveResponse> PostRecieveDetails([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/NocRecieve/PostRecieveDetails";
                //PostRecieveResponse response = generalUtility.InvokePostHttpClient<PostRecieveResponse, PostRecieveRequest>(Request, Uri);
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
