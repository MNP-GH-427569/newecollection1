
using ECOLLECTIONPUBLIC.Models.Request;
using ECOLLECTIONPUBLIC.Models.Response;
using ECOLLECTIONPUBLIC.RSA;
using ECOLLECTIONPUBLIC.Utilities;

using ECOLLECTIONPUBLIC.V1.Models.Response;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ECOLLECTIONPUBLIC.Controllers
{
    [Produces("application/json")]
    [Route("api/v1/TokenValidator")]
    public class TokenValidatorController : Controller
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();
        [HttpPost("TokenValidate")]
        public ActionResult<ValidTokenResponse> Token([FromBody] TokenRequest Request)
        {
            if (ModelState.IsValid)
            {
                //var token = HttpContext.Request.Headers["Authorization"];

              //  string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/TokenValidator/TokenValidate";
                Request.employeeId = new RsaEncHelper().Decrypt(Request.employeeId);
                Request.branchID = new RsaEncHelper().Decrypt(Request.branchID);
                Request.token = new RsaEncHelper().Decrypt(Request.token);


                LoginCollectionResponse response = generalUtility.InvokePostHttpClient<LoginCollectionResponse, TokenRequest>(Request, Uri);
                response.empCode = new RsaEncHelper().Encrypt(response.empCode);
                response.firmID = new RsaEncHelper().Encrypt(response.firmID);
                response.firmName = new RsaEncHelper().Encrypt(response.firmName);

                response.productID = new RsaEncHelper().Encrypt(response.productID);
                response.branchID = new RsaEncHelper().Encrypt(response.branchID);
                response.branchName = new RsaEncHelper().Encrypt(response.branchName);
                response.employeeName = new RsaEncHelper().Encrypt(response.employeeName);
                response.token = new RsaEncHelper().Encrypt(response.token);
                response.loginKey = new RsaEncHelper().Encrypt(response.loginKey);
              //  LoginCollectionResponse response1 = generalUtility.InvokePostHttpClient<LoginCollectionResponse, TokenRequest>(Request, Uri);

                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        //[HttpPost("ValidateTokenWithEmpCode")]
        //public ActionResult<ValidTokenResponse> ValidateTokenWithEmpCode([FromBody] EncryptedRequest Request)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        //var token = HttpContext.Request.Headers["Authorization"];

        //        string str = Request.inputdata;
        //        string Uri = appConfiguration.BaseUrlGen + "v1/TokenValidator/ValidateTokenWithEmpCode";
        //        //ValidTokenResponse response = generalUtility.InvokePostHttpClient<ValidTokenResponse, ValidateTokenWithEmpcodeRequest>(request, Uri);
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
        [TokenValidator]
        [HttpPost("updateTokenWhenLogout")]
        public ActionResult<updateTokenWhenLogoutResponse> updateTokenWhenLogout([FromBody] TokenRequest Request)
        {
            if (ModelState.IsValid)
            {
                //var token = HttpContext.Request.Headers["Authorization"];

                Request.employeeId = new RsaEncHelper().Decrypt(Request.employeeId);
                Request.branchID = new RsaEncHelper().Decrypt(Request.branchID);
                Request.token = new RsaEncHelper().Decrypt(Request.token);


                string Uri = appConfiguration.BaseUrlGen + "v1/TokenValidator/updateTokenWhenLogout";
                LoginCollectionResponse response = generalUtility.InvokePostHttpClient<LoginCollectionResponse, TokenRequest>(Request, Uri);
                response.empCode = new RsaEncHelper().Encrypt(response.empCode);
                response.firmID = new RsaEncHelper().Encrypt(response.firmID);
                response.firmName = new RsaEncHelper().Encrypt(response.firmName);

                response.productID = new RsaEncHelper().Encrypt(response.productID);
                response.branchID =new RsaEncHelper().Encrypt(response.branchID);
                response.branchName = new RsaEncHelper().Encrypt(response.branchName);
                response.employeeName = new RsaEncHelper().Encrypt(response.employeeName);
                response.token = new RsaEncHelper().Encrypt(response.token);
                response.loginKey = new RsaEncHelper().Encrypt(response.loginKey);
               // LoginCollectionResponse response1 = generalUtility.InvokePostHttpClient<LoginCollectionResponse, TokenRequest>(Request, Uri);

                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPost("GetotpemployeeData")]
        public ActionResult<EmployeResponse> GetotpemployeeData([FromBody] TokenRequest Request)
        {
            if (ModelState.IsValid)
            {
                //var token = HttpContext.Request.Headers["Authorization"];

                Request.employeeId = new RsaEncHelper().Decrypt(Request.employeeId);
                Request.branchID = new RsaEncHelper().Decrypt(Request.branchID);
                Request.token = new RsaEncHelper().Decrypt(Request.token);


                string Uri = appConfiguration.BaseUrlGen + "v1/TokenValidator/GetotpemployeeData";
                LoginCollectionResponse response = generalUtility.InvokePostHttpClient<LoginCollectionResponse, TokenRequest>(Request, Uri);
                response.empCode = new RsaEncHelper().Encrypt(response.empCode);
                response.firmID = new RsaEncHelper().Encrypt(response.firmID);
                response.firmName = new RsaEncHelper().Encrypt(response.firmName);

                response.productID = new RsaEncHelper().Encrypt(response.productID);
                response.branchID = (new RsaEncHelper().Encrypt(response.branchID));
                response.branchName = new RsaEncHelper().Encrypt(response.branchName);
                response.employeeName = new RsaEncHelper().Encrypt(response.employeeName);
                response.token = new RsaEncHelper().Encrypt(response.token);
                response.loginKey = new RsaEncHelper().Encrypt(response.loginKey);
              //  LoginCollectionResponse response1 = generalUtility.InvokePostHttpClient<LoginCollectionResponse, TokenRequest>(Request, Uri);

                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}
