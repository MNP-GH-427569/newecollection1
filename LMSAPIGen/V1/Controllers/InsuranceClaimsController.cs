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
    [Route("api/v1/InsuranceClaimsController")]
    public class InsuranceClaimsController : ControllerBase
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();

        [HttpPost("InsuranceClaimMakerInsertdata")]
        public ActionResult<InsuranceinsertResponce> Post([FromBody]InsuranceinsertRequest request)
        {
            if (ModelState.IsValid)
            {
               // string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/InsuranceClaimsController /InsuranceClaimMakerInsertdata";
                InsuranceinsertResponce response = generalUtility.InvokePostHttpClient<InsuranceinsertResponce, InsuranceinsertRequest>(request, Uri);
               // EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("InsuranceClaimMakerFetchdata")]
        public ActionResult<InsuranceClaimsResponse> Post1([FromBody]InsuranceClaimsRequest request)
        {
            if (ModelState.IsValid)
            {
                // string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/InsuranceClaimsController /InsuranceClaimMakerFetchdata";
                InsuranceClaimsResponse response = generalUtility.InvokePostHttpClient<InsuranceClaimsResponse, InsuranceClaimsRequest>(request, Uri);
                // EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("InsuranceDocumentUpload")]
        public ActionResult<InsuranceDocumentUploadResponse> Post2([FromBody]InsuranceDocumentUploadRequest request)
        {
            if (ModelState.IsValid)
            {
                // string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/InsuranceClaimsController /InsuranceDocumentUpload";
                InsuranceDocumentUploadResponse response = generalUtility.InvokePostHttpClient<InsuranceDocumentUploadResponse, InsuranceDocumentUploadRequest>(request, Uri);
                // EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("HospitalDocumentUpload")]
        public ActionResult<InsuranceDocumentUploadResponse> Post([FromBody]hospitalInsuranceDocumentUploadRequest request)
        {
            if (ModelState.IsValid)
            {
                // string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/InsuranceClaimsController /HospitalDocumentUpload";
                InsuranceDocumentUploadResponse response = generalUtility.InvokePostHttpClient<InsuranceDocumentUploadResponse, hospitalInsuranceDocumentUploadRequest>(request, Uri);
                // EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("InsuranceClaimCheckerFetchdata")]
        public ActionResult<ClaimCheckerFetchdataResponse> get([FromQuery]ClaimCheckerFetchdataRequest Request)
        {
            if (ModelState.IsValid)
            {
                string Uri = appConfiguration.BaseUrlGen + "v1/InsuranceClaimsController /InsuranceClaimCheckerFetchdata?Loan_id=" + Request.Loan_id + "&flag="+Request.flag+"";

                ClaimCheckerFetchdataResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<ClaimCheckerFetchdataResponse>(Uri, null);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("InsuranceClaimCheckerinsertion")]
        public ActionResult<ClaimCheckerinsertResponse> Post([FromBody]ClaimCheckerinsertRequest request)
        {
            if (ModelState.IsValid)
            {
                // string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/InsuranceClaimsController /InsuranceClaimCheckerinsertion";
                ClaimCheckerinsertResponse response = generalUtility.InvokePostHttpClient<ClaimCheckerinsertResponse, ClaimCheckerinsertRequest>(request, Uri);
                // EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("insuranceclaimViewer")]
        public ActionResult<hospitalclaimviewerResponse> GetPageDetails([FromQuery]hospitalclaimviewerRequest Request)
        {
            if (ModelState.IsValid)
            {
                string Uri = appConfiguration.BaseUrlGen + "v1/InsuranceClaimsController /insuranceclaimViewer?Loan_id=" + Request.Loan_id + "&flag=" + Request.flag + "";
                hospitalclaimviewerResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<hospitalclaimviewerResponse>(Uri, null);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}
