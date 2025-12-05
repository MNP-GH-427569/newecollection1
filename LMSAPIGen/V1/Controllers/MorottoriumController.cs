using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using LMSAPIGen.V1.Models.Response;
using LMSAPIGen.V1.Models.Properties;
using LMSAPIGen.V1.Models.Request;
using LMSAPIGen.V1.Utilities;
namespace LMSAPIGen.V1.Controllers
{
    [TokenValidator]
    [Produces("application/json")]
    [Route("api/v1/MorottoriumApproval")]
    public class MorottoriumController : Controller
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();
        EncryptedResponse nwresponse = new EncryptedResponse();
        [HttpGet("getMorottoriumData")]
        public ActionResult<MorottoriumResponse> Get(string _branchID, string _firmID)
        {
            if (ModelState.IsValid)
            {
                string branchID = generalUtility.DecryptPassword(_branchID);
                string firmID = generalUtility.DecryptPassword(_firmID);
                int branchID1 = Convert.ToInt32(branchID);
                int firmID1 = Convert.ToInt32(firmID);
                string Uri = appConfiguration.BaseUrlGen + "v1/MorottoriumApproval/getMorottoriumData?_branchID=" + branchID1 + "&_firmID=" + firmID1 + "";
                //MorottoriumResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<MorottoriumResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getBranchData")]
        public ActionResult<BranchMasterResponse> Get([FromQuery]FirmRequest _firmRequest)
        {
            if (ModelState.IsValid)
            {
                string firmID = generalUtility.DecryptPassword(_firmRequest.FIRM_ID);
                int firmID1 = Convert.ToInt32(firmID);
                string Uri = appConfiguration.BaseUrlGen + "v1/MorottoriumApproval/getBranchData?FIRM_ID=" + firmID1 + "";
                //BranchMasterResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<BranchMasterResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpGet("GetMoratoriumRequest")]
        public ActionResult<LoanOutstandingResponse> GetMoratoriumRequest([FromQuery]MorotoriumRequest request)
        {
            if (ModelState.IsValid)
            {
                string firmid = generalUtility.DecryptPassword(request.FIRM_ID);
                string productid = generalUtility.DecryptPassword(request.Product_ID);
                string loanid = generalUtility.DecryptPassword(request.Loan_ID);
                int firmid1 = Convert.ToInt32(firmid);
                int productid1 = Convert.ToInt32(productid);
                string Uri = appConfiguration.BaseUrlGen + "v1/MorottoriumApproval/GetMoratoriumRequest?FIRM_ID=" + firmid1 + "&Product_ID=" + productid1 + "&Loan_ID=" + loanid + "";

                //LoanOutstandingResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<LoanOutstandingResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("AdMorottorium")]
        public ActionResult<MorottoriumPostResponse> AdMorottorium([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/MorottoriumApproval/AdMorottorium";

                //MorottoriumPostResponse response = generalUtility.InvokePostHttpClient<MorottoriumPostResponse, MorottoriumPostRequest>(request,Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("getMorottoriumDetails")]
        public ActionResult<MorottoriumGetResponse> getMorottoriumDetails([FromBody] EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/MorottoriumApproval/getMorottoriumDetails";

                //MorottoriumGetResponse response = generalUtility.InvokePostHttpClient<MorottoriumGetResponse, MorottoriumGetRequest>(request, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("SaveMorottorium")]
        public ActionResult<MorottoriumPostResponse> SaveMorottorium([FromBody] EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/MorottoriumApproval/SaveMorottorium";

                //MorottoriumPostResponse response = generalUtility.InvokePostHttpClient<MorottoriumPostResponse, MorottoriumSaveRequest>(request, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getMorottoriumDataforEntry")]
        public ActionResult<getMorottoriumDataforEntryResponse> getMorottoriumDataforEntry([FromQuery]getMorottoriumDataforEntryRequest request)
        {
            if (ModelState.IsValid)
            {
                string branchid = generalUtility.DecryptPassword(request.branch_id);
                string firmid = generalUtility.DecryptPassword(request.firm_id);
                string productid = generalUtility.DecryptPassword(request.product_id);
                string loanid = generalUtility.DecryptPassword(request.loan_id);
                int branchid1 = Convert.ToInt32(branchid);
                int firmid1 = Convert.ToInt32(firmid);
                int productid1 = Convert.ToInt32(productid);
                string Uri = appConfiguration.BaseUrlGen + "v1/MorottoriumApproval/getMorottoriumDataforEntry?branch_id=" + branchid1 + "&firm_id=" + firmid1 + "&product_id=" + productid1 + "&loan_id=" + loanid + "";

                //getMorottoriumDataforEntryResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<getMorottoriumDataforEntryResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getMorottoriumDataforApproval")]
        public ActionResult<getMorottoriumDataforApprovalResponse> getMorottoriumDataforApproval([FromQuery]getMorottoriumDataforEntryRequest request)
        {
            if (ModelState.IsValid)
            {
                string branchid = generalUtility.DecryptPassword(request.branch_id);
                string firmid = generalUtility.DecryptPassword(request.firm_id);
                string productid = generalUtility.DecryptPassword(request.product_id);
                string loanid = generalUtility.DecryptPassword(request.loan_id);
                int branchid1 = Convert.ToInt32(branchid);
                int firmid1 = Convert.ToInt32(firmid);
                int productid1 = Convert.ToInt32(productid);
                string Uri = appConfiguration.BaseUrlGen + "v1/MorottoriumApproval/getMorottoriumDataforApproval?branch_id=" + branchid1 + "&firm_id=" + firmid1 + "&product_id=" + productid1 + "&loan_id=" + loanid + "";

                //getMorottoriumDataforApprovalResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<getMorottoriumDataforApprovalResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("PostMorottoriumApproval")]
        public ActionResult<MorottoriumPostResponse> PostMorottoriumApproval([FromBody] EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/MorottoriumApproval/PostMorottoriumApproval";

                //MorottoriumPostResponse response = generalUtility.InvokePostHttpClient<MorottoriumPostResponse, PostMorottoriumApprovalRequest>(request, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getMorottoriumCancelDataforRequest")]
        public ActionResult<getMorottoriumDataforApprovalResponse> getMorottoriumCancelDataforRequest([FromQuery]getMorottoriumDataforEntryRequest request)
        {
            if (ModelState.IsValid)
            {
                string branchid = generalUtility.DecryptPassword(request.branch_id);
                string firmid = generalUtility.DecryptPassword(request.firm_id);
                string productid = generalUtility.DecryptPassword(request.product_id);
                string loanid = generalUtility.DecryptPassword(request.loan_id);
                int branchid1 = Convert.ToInt32(branchid);
                int firmid1 = Convert.ToInt32(firmid);
                int productid1 = Convert.ToInt32(productid);
                string Uri = appConfiguration.BaseUrlGen + "v1/MorottoriumApproval/getMorottoriumCancelDataforRequest?branch_id=" + branchid1 + "&firm_id=" + firmid1 + "&product_id=" + productid1 + "&loan_id=" + loanid + "";

                //getMorottoriumDataforApprovalResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<getMorottoriumDataforApprovalResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getMorottoriumCancelDataforApproval")]
        public ActionResult<getMorottoriumDataforApprovalResponse> getMorottoriumCancelDataforApproval([FromQuery]getMorottoriumDataforEntryRequest request)
        {
            if (ModelState.IsValid)
            {
                string branchid = generalUtility.DecryptPassword(request.branch_id);
                string firmid = generalUtility.DecryptPassword(request.firm_id);
                string productid = generalUtility.DecryptPassword(request.product_id);
                string loanid = generalUtility.DecryptPassword(request.loan_id);
                int branchid1 = Convert.ToInt32(branchid);
                int firmid1 = Convert.ToInt32(firmid);
                int productid1 = Convert.ToInt32(productid);
                string Uri = appConfiguration.BaseUrlGen + "v1/MorottoriumApproval/getMorottoriumCancelDataforApproval?branch_id=" + branchid1 + "&firm_id=" + firmid1 + "&product_id=" + productid1 + "&loan_id=" + loanid + "";

                //getMorottoriumDataforApprovalResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<getMorottoriumDataforApprovalResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }


    }
}
