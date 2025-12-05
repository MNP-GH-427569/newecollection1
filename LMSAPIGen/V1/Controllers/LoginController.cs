
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using LMSAPIGen.V1.Models.Response;
using LMSAPIGen.V1.Models.Properties;
using LMSAPIGen.V1.Models.Request;
using LMSAPIGen.V1.Utilities;
using Microsoft.Extensions.Primitives;
using System.Linq;
using System.Net.Http;
using static LMSAPIGen.V1.Utilities.GeneralUtility;

namespace LMSAPIGen.V1.Controllers
{    
//    [Route("api/v1/[controller]")]
//    [ApiController]
[Produces("application/json")]
[Route("api/v1/Login")]
public class LoginController : Controller
    {

        

        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();
        //[HttpPost]
        //public ActionResult<LoginResponse> Post([FromBody] EncryptedRequest Request)
        //{
        //    if (ModelState.IsValid)
        //    {


        //        string str = Request.inputdata;
        //        string Uri = appConfiguration.BaseUrlGen + "v1/Login";
        //        //LoginResponse response = generalUtility.InvokePostHttpClient<LoginResponse, LoginRequest>(userLogin, Uri);
        //        EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
        //        //if (response.message == "UnAuthorized")
        //        //{
        //        //    return Unauthorized();
        //        //}
        //        return Ok(response);
        //    }
        //    else
        //    {
        //        return BadRequest(ModelState);
        //    }
        //}

        [HttpPost]
        public ActionResult<LoginResponse> Post([FromBody] EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                //string authHeader = string.Empty;

                //if (Request.Headers.TryGetValue("Authorization", out StringValues authToken))
                //{
                //    authHeader = authToken.First();
                //}
                //else
                //{
                //    return Forbid();
                //}
                var token = HttpContext.Request.Headers["Authorization"];

                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/Login";

                //LoginResponse response = generalUtility.InvokePostHttpClient<LoginResponse, LoginRequest>(userLogin, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp2(str, Uri, token);
                if(response.message== "UnAuthorized")
                {
                    return Unauthorized();
                }
                
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPost("DeleteLogin")]
        public ActionResult<LogoutResponse> Delete([FromBody]LogoutRequest logoutRequest)
        {
            LogoutResponse logoutResponse = new LogoutResponse();
            if (ModelState.IsValid)
            {               
                string Uri = appConfiguration.BaseUrlGen + "v1/Login/DeleteLogin";
                LogoutResponse response = generalUtility.InvokePostHttpClient<LogoutResponse, LogoutRequest>(logoutRequest, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }

        }
    }
}