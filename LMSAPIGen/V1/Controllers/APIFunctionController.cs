using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using LMSAPIGen.V1.Models.Response;

using LMSAPIGen.V1.Models.Request;
using LMSAPIGen.V1.Utilities;
using System;

namespace LMSAPIGen.V1.Controllers
{
    [Produces("application/json")]
    [Route("api/v1/APIFunctions")]
    public class APIFunctionController : Controller
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();
        [HttpPost]
        public ActionResult<APIResponse> Get([FromQuery]EncryptedRequest Request, string isTablewise)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string isTablewise1 = generalUtility.DecryptPassword(isTablewise);

                string Uri = appConfiguration.BaseUrlGen + "v1/APIFunctions?isTablewise" + Convert.ToInt32(isTablewise1)  + "";
                // APIResponse response = generalUtility.InvokePostHttpClient<APIResponse, APIFunctionRequest>(aPIRequest, Uri);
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
