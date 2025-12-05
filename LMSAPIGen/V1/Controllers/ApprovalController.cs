using DataAccessLibrary;
using LMSAPIGen.V1.Models.Request;
using LMSAPIGen.V1.Models.Response;
using LMSAPIGen.V1.Utilities;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AppConfiguration = LMSAPIGen.V1.Utilities.AppConfiguration;

namespace LMSAPIGen.V1.Controllers
{
    [TokenValidator]
    [Route("api/v1/Approvals")]
    [ApiController]
    public class ApprovalController : Controller
    {
        [HttpPost("GetApproval")]
        public ActionResult<ApprovalResponses> GetDetailsForApproval([FromBody]EncryptedRequest Request)
        {
            GeneralUtility generalUtility = new GeneralUtility();
            AppConfiguration appConfiguration = new AppConfiguration();
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/Approval/GetApproval";
                //ApprovalResponses response = generalUtility.InvokePostHttpClient<ApprovalResponses, ApprovalRequest>(request, Uri);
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
