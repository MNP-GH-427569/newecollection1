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
    [Route("api/v1/LoanLinking1")]
    [ApiController]
    public class LoanLinking1Controller : Controller
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();
        [HttpPost("Add1")]
        public ActionResult<LoanLinkingResponse> Post([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/LoanLinking1/Add1";
                //LoanLinkingResponse response = generalUtility.InvokePostHttpClient<LoanLinkingResponse, LoanLinkingRequest>(request, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);

            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("GetLinkedList1")]
        public ActionResult<GetLoanLinkingResponse> GetDtl([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/LoanLinking1/GetLinkedList1";
                //GetLoanLinkingResponse response = generalUtility.InvokePostHttpClient<GetLoanLinkingResponse, GetLoanLinkingRequest>(request, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("DeLink1")]
        public ActionResult<LoanLinkingResponse> Add([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/LoanLinking1/DeLink1";
                //LoanLinkingResponse response = generalUtility.InvokePostHttpClient<LoanLinkingResponse, LoanDeLinkingRequest>(request, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPost("GetLinkedDetails1")]
        public ActionResult<GetLinkedResponse> GetLinkedDetails([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/LoanLinking1/GetLinkedDetails1";
                //GetLinkedResponse response = generalUtility.InvokePostHttpClient<GetLinkedResponse, GetLoanLinkingRequest>(request, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("GetDeLinkedDetails1")]
        public ActionResult<DelinkResponse> GetDeLinkedDetails([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/LoanLinking1/GetDeLinkedDetails1";
                //DelinkResponse response = generalUtility.InvokePostHttpClient<DelinkResponse, GetLoanLinkingRequest>(request, Uri);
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
