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
    [Produces("application/json")]
    [Route("api/v1/RepoAllocation")]
    public class RepoAllocationController : Controller
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();
        [HttpPost("GetData")]
        public ActionResult<RepoAllocationResponse> get([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/RepoAllocation/GetData";
                //TerminationResponse response = generalUtility.InvokePostHttpClient<TerminationResponse, TerminationRequest>(request, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("GetEmpData")]
        public ActionResult<RepoEmpResponse> getData([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/RepoAllocation/GetEmpData";
                //TerminationResponse response = generalUtility.InvokePostHttpClient<TerminationResponse, TerminationRequest>(request, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("RepoRequest")]
        public ActionResult<RepoResponse> AddData([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/RepoAllocation/RepoRequest";
                //TerminationResponse response = generalUtility.InvokePostHttpClient<TerminationResponse, TerminationRequest>(request, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("RepoApprove")]
        public ActionResult<RepoApproveResponse> AddData1([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/RepoAllocation/RepoApprove";
                //TerminationResponse response = generalUtility.InvokePostHttpClient<TerminationResponse, TerminationRequest>(request, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPost("Approveget")]
        public ActionResult<RepoResponse> Approveget([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/RepoAllocation/Approveget";
                //TerminationResponse response = generalUtility.InvokePostHttpClient<TerminationResponse, TerminationRequest>(request, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPost("Reallocation")]
        public ActionResult<ReallocateResponse> Reallocation([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/RepoAllocation/Reallocation";
                //TerminationResponse response = generalUtility.InvokePostHttpClient<TerminationResponse, TerminationRequest>(request, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPost("reportget")]
        public ActionResult<ReportgetResponse> reportget([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/RepoAllocation/reportget";
                //TerminationResponse response = generalUtility.InvokePostHttpClient<TerminationResponse, TerminationRequest>(request, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("add_user")]
        public ActionResult<ReallocateResponse> add_user([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/RepoAllocation/add_user";
                //TerminationResponse response = generalUtility.InvokePostHttpClient<TerminationResponse, TerminationRequest>(request, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPost("Reallocationget")]
        public ActionResult<RepoResponse> Reallocationget([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/RepoAllocation/Reallocationget";
                //TerminationResponse response = generalUtility.InvokePostHttpClient<TerminationResponse, TerminationRequest>(request, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPost("productlist")]
        public ActionResult<productlistResponse> productlist([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/RepoAllocation/productlist";
                //TerminationResponse response = generalUtility.InvokePostHttpClient<TerminationResponse, TerminationRequest>(request, Uri);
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
