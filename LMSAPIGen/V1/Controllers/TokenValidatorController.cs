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
    [Produces("application/json")]
    [Route("api/v1/TokenValidator")]
    public class TokenValidatorController : Controller
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();
        [HttpPost("TokenValidate")]
        public ActionResult<ValidTokenResponse> Token([FromBody] EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                //var token = HttpContext.Request.Headers["Authorization"];

                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/TokenValidator/TokenValidate";
                //ValidTokenResponse response = generalUtility.InvokePostHttpClient<ValidTokenResponse, ValidTokenRequest>(request, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                //if (response.message == "UnAuthorized")
                //{
                //    return Unauthorized();
                //}
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("ValidateTokenWithEmpCode")]
        public ActionResult<ValidTokenResponse> ValidateTokenWithEmpCode([FromBody] EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                //var token = HttpContext.Request.Headers["Authorization"];

                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/TokenValidator/ValidateTokenWithEmpCode";
                //ValidTokenResponse response = generalUtility.InvokePostHttpClient<ValidTokenResponse, ValidateTokenWithEmpcodeRequest>(request, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                //if (response.message == "UnAuthorized")
                //{
                //    return Unauthorized();
                //}
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [TokenValidator]
        [HttpPost("updateTokenWhenLogout")]
        public ActionResult<updateTokenWhenLogoutResponse> updateTokenWhenLogout([FromBody] EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                //var token = HttpContext.Request.Headers["Authorization"];

                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/TokenValidator/updateTokenWhenLogout";
                //updateTokenWhenLogoutResponse response = generalUtility.InvokePostHttpClient<updateTokenWhenLogoutResponse, ValidateTokenWithEmpcodeRequest>(request, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                //if (response.message == "UnAuthorized")
                //{
                //    return Unauthorized();
                //}
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        //[HttpPost("GetotpemployeeData")]
        //public ActionResult<EmployeResponse> GetotpemployeeData([FromBody] EncryptedRequest Request)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        //var token = HttpContext.Request.Headers["Authorization"];

        //        string str = Request.inputdata;
        //        string Uri = appConfiguration.BaseUrlGen + "v1/TokenValidator/GetotpemployeeData";
        //        //EmployeResponse response = generalUtility.InvokePostHttpClient<EmployeResponse, EmployeRequest>(request, Uri);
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

        [HttpPost("GetotpemployeeData")]
        public ActionResult<EmployeResponse> GetotpemployeeData([FromBody] EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                var token = HttpContext.Request.Headers["Authorization"];

                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/TokenValidator/GetotpemployeeData";
                //EmployeResponse response = generalUtility.InvokePostHttpClient<EmployeResponse, EmployeRequest>(request, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp2(str, Uri, token);
                if (response.message == "UnAuthorized")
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
    }
}
