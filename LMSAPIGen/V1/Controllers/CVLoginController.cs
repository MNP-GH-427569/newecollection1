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
    [Route("api/v1/CVLogin")]
    [ApiController]
    public class CVLoginController : Controller
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();
        [HttpPost("UserLogin")]
        public ActionResult<CVLoginResponse> UserLogin([FromBody]CVLoginRequest request)
        {
            if (ModelState.IsValid)
            {
                string Uri = appConfiguration.BaseUrlGen + "v1/CVLogin/UserLogin";
                CVLoginResponse response = generalUtility.InvokePostHttpClient<CVLoginResponse, CVLoginRequest>(request, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("GetBranchList")]
        public ActionResult<CVLoginBranchResponse> GetBranchList([FromBody]CVLoginBranchRequest request)
        {
            if (ModelState.IsValid)
            {
                string Uri = appConfiguration.BaseUrlGen + "v1/CVLogin/GetBranchList";
                CVLoginBranchResponse response = generalUtility.InvokePostHttpClient<CVLoginBranchResponse, CVLoginBranchRequest>(request, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}
