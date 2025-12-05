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
    [Route("api/v1/LoanMarking")]
    public class LoanMarkingController : Controller
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();
        EncryptedResponse nwresponse = new EncryptedResponse();
        [HttpPost("AddLoanMarking")]
        public ActionResult<AddLoanMarkingResponse> Add([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/LoanMarking/AddLoanMarking";
                //AddLoanMarkingResponse response = generalUtility.InvokePostHttpClient<AddLoanMarkingResponse, AddLoanMarkingRequest>(Request, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPost("ApprovalLoanMarking")]
        public ActionResult<AddLoanMarkingResponse> Update([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/LoanMarking/ApprovalLoanMarking";
                //AddLoanMarkingResponse response = generalUtility.InvokePostHttpClient<AddLoanMarkingResponse, LoanMarkingApprovalRequest>(Request, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPost("GetLoanMarking")]
        public ActionResult<LoanMarkingResponse> Get([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/LoanMarking/GetLoanMarking";
                //LoanMarkingResponse response = generalUtility.InvokePostHttpClient<LoanMarkingResponse, LoanMarkingRequest>(Request, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPost("UpdateLoanMarking")]
        public ActionResult<AddLoanMarkingResponse> Update1([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/LoanMarking/UpdateLoanMarking";
                //AddLoanMarkingResponse response = generalUtility.InvokePostHttpClient<AddLoanMarkingResponse, UpdateLoanMarkingRequest>(Request, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPost("RemoveLoanMarking")]
        public ActionResult<AddLoanMarkingResponse> Remove([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/LoanMarking/RemoveLoanMarking";
                //AddLoanMarkingResponse response = generalUtility.InvokePostHttpClient<AddLoanMarkingResponse, UpdateLoanMarkingRequest>(Request, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpGet("GetRepoAgency")]
        public ActionResult<RepoAgencyResponse> Get()
        {
            if (ModelState.IsValid)
            {
                string Uri = appConfiguration.BaseUrlGen + "v1/LoanMarking/GetRepoAgency";
                //RepoAgencyResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<RepoAgencyResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPost("GetAssetDetails")]
        public ActionResult<AssetDetailResponse> GetAsset([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/LoanMarking/GetAssetDetails";
                //AssetDetailResponse response = generalUtility.InvokePostHttpClient<AssetDetailResponse, LoanMarkingRequest>(Request, Uri);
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
