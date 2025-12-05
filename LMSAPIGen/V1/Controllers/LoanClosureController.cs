using LMSAPIGen.V1.Utilities;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LMSAPIGen.V1.Models.Request;
using LMSAPIGen.V1.Models.Response;


namespace LMSAPIGen.V1.Controllers
{
    [TokenValidator]
    [Produces("application/json")]
    [Route("api/v1/LoanClosure")]

    
    public class LoanClosureController : Controller
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();
        [HttpPost("LoanClosureRequestPost")]
        public ActionResult<LoanClosureResponse> LoanClosureRequestPost([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata; 
                string Uri = appConfiguration.BaseUrlGen + "v1/LoanClosure/LoanClosureRequestPost";
                //LoanClosureResponse response = generalUtility.InvokePostHttpClient<LoanClosureResponse, LoanClosureRequest>(request, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);

            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("getClosureData")]
        public ActionResult<LoanClosureGetResponse> getClosureData([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/LoanClosure/getClosureData";
                //LoanClosureGetResponse response = generalUtility.InvokePostHttpClient<LoanClosureGetResponse, LoanClosureGetRequest>(request, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);

            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("LoanClosureApprovalPost")]
        public ActionResult<LoanClosureApprovalResponse> LoanClosureApprovalPost([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/LoanClosure/LoanClosureApprovalPost";
                //LoanClosureApprovalResponse response = generalUtility.InvokePostHttpClient<LoanClosureApprovalResponse, LoanClosureApprovalRequest>(request, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);

            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("getLoanClosureApprovalGet")]
        public ActionResult<LoanClosureApprovalGetResponse> getLoanClosureApprovalGet([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/LoanClosure/getLoanClosureApprovalGet";
                //LoanClosureApprovalGetResponse response = generalUtility.InvokePostHttpClient<LoanClosureApprovalGetResponse, LoanClosureApprovalGetRequest>(request, Uri);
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
