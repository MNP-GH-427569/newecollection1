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
    [Route("api/v1/LoanMarking1")]
    public class LoanMarking1Controller : Controller
    {

        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();
        EncryptedResponse nwresponse = new EncryptedResponse();
        [HttpPost("AddLoanMarking1")]
        public ActionResult<AddLoanMarkingResponse> Add1([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/LoanMarking1/AddLoanMarking1";
                //AddLoanMarkingResponse response = generalUtility.InvokePostHttpClient<AddLoanMarkingResponse, AddLoanMarkingRequest>(Request, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);

            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPost("ApprovalLoanMarking1")]
        public ActionResult<AddLoanMarkingResponse> Update1([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/LoanMarking1/ApprovalLoanMarking1";
                //AddLoanMarkingResponse response = generalUtility.InvokePostHttpClient<AddLoanMarkingResponse, LoanMarkingApprovalRequest>(Request, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPost("GetLoanMarking1")]
        public ActionResult<LoanMarkingResponse> Get1([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/LoanMarking1/GetLoanMarking1";
                //LoanMarkingResponse response = generalUtility.InvokePostHttpClient<LoanMarkingResponse, LoanMarkingRequest>(Request, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPost("UpdateLoanMarking1")]
        public ActionResult<AddLoanMarkingResponse> Update11([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/LoanMarking1/UpdateLoanMarking1";
                //AddLoanMarkingResponse response = generalUtility.InvokePostHttpClient<AddLoanMarkingResponse, UpdateLoanMarkingRequest>(Request, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPost("RemoveLoanMarking1")]
        public ActionResult<AddLoanMarkingResponse> Remove1([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/LoanMarking1/RemoveLoanMarking1";
                //AddLoanMarkingResponse response = generalUtility.InvokePostHttpClient<AddLoanMarkingResponse, UpdateLoanMarkingRequest>(Request, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpGet("GetRepoAgency1")]
        public ActionResult<RepoAgencyResponse> Get1()
        {
            if (ModelState.IsValid)
            {
                string Uri = appConfiguration.BaseUrlGen + "v1/LoanMarking1/GetRepoAgency1";
                //RepoAgencyResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<RepoAgencyResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPost("GetAssetDetails1")]
        public ActionResult<AssetDetailResponse> GetAsset1([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/LoanMarking1/GetAssetDetails1";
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
