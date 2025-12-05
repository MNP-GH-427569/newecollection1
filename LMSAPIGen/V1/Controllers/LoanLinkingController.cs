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
    [Route("api/v1/LoanLinking")]
    [ApiController]
    public class LoanLinkingController:Controller
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();
        [HttpPost("Add")]
        public ActionResult<LoanLinkingResponse> Post([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/LoanLinking/Add";
                //LoanLinkingResponse response = generalUtility.InvokePostHttpClient<LoanLinkingResponse, LoanLinkingRequest>(request, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("GetLinkedList")]
        public ActionResult<GetLoanLinkingResponse> GetDtl([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/LoanLinking/GetLinkedList";
                //GetLoanLinkingResponse response = generalUtility.InvokePostHttpClient<GetLoanLinkingResponse, GetLoanLinkingRequest>(request, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("DeLink")]
        public ActionResult<LoanLinkingResponse> Add([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/LoanLinking/DeLink";
                //LoanLinkingResponse response = generalUtility.InvokePostHttpClient<LoanLinkingResponse, LoanDeLinkingRequest>(request, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
       
        [HttpPost("GetLinkedDetails")]
        public ActionResult<GetLinkedResponse> GetLinkedDetails([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/LoanLinking/GetLinkedDetails";
                //GetLinkedResponse response = generalUtility.InvokePostHttpClient<GetLinkedResponse, GetLoanLinkingRequest>(request, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("GetDeLinkedDetails")]
        public ActionResult<DelinkResponse> GetDeLinkedDetails([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/LoanLinking/GetDeLinkedDetails";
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
