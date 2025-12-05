using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using LMSAPIGen.V1.Models.Response;
using LMSAPIGen.V1.Models.Properties;
using LMSAPIGen.V1.Models.Request;
using LMSAPIGen.V1.Utilities;
using System;
using Microsoft.Net.Http.Headers;
using Microsoft.AspNetCore.Authorization;

namespace LMSAPIGen.V1.Controllers
{
     [TokenValidator]
    [Produces("application/json")]
    [Route("api/v1/DisbursementCancel")]
    public class DisbursementCancelController : Controller
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();
        [HttpPost]
        public ActionResult<DisbursementCancelResponse> DisbursementCancel([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/DisbursementCancel/Cancel";
                //var token = HttpContext.Request.Headers["Authorization"];

                //string Uri = "http://localhost:62710/api/v1/DisbursementCancel/Cancel";
                //DisbursementCancelResponse response = generalUtility.InvokePostHttpClient<DisbursementCancelResponse, DisbursementCancelRequest>(request, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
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
        [HttpPost("DisbursementCancelGetData")]
        public ActionResult<DisbursementCancelGetResponse> DisbursementCancelGetData([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/DisbursementCancel/DisbursementCancelGetData";
                //DisbursementCancelGetResponse response = generalUtility.InvokePostHttpClient<DisbursementCancelGetResponse, DisbursementCancelGetRequest>(disbursementCancelGetRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);

                return Ok(response);

            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getLoanCancelRefundDetails")]
        public ActionResult<LoanCancellationRefundGetResponse> getLoanCancelRefundDetails([FromQuery]LoanCancellationRefundGetRequest loanGetDataRequest)
        {
            if (ModelState.IsValid)
            {
                //string token = HttpContext.Request.Headers["Authorization"];

                //string[] value = token.Split("QCMkJV4mKg==");
                //string key = value[1];

                
                string firmid = generalUtility.DecryptPassword(loanGetDataRequest.FIRM_ID);
                string productid = generalUtility.DecryptPassword(loanGetDataRequest.Product_ID);
                string loanid = generalUtility.DecryptPassword(loanGetDataRequest.LOAN_ID);
                string BranchID1 = generalUtility.DecryptPassword(loanGetDataRequest.BranchID);
                string InputData1 = generalUtility.DecryptPassword(loanGetDataRequest.InputData);
                int firmid1 = Convert.ToInt32(firmid);
                int productid1 = Convert.ToInt32(productid);
                int BranchID2 = Convert.ToInt32(BranchID1);
                string Uri = appConfiguration.BaseUrlGen + "v1/DisbursementCancel/getLoanCancelRefundDetails?FIRM_ID=" + firmid1 + "&PRODUCT_ID=" + productid1 + "&LOAN_ID=" + loanid + "&BranchID=" + BranchID2 + "&InputData=" + InputData1;
                //LoanCancellationRefundGetResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<LoanCancellationRefundGetResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getLoanCancelRefundDetailsForApproval")]
        public ActionResult<LoanCancellationRefundGetResponse> getLoanCancelRefundDetailsForApproval([FromQuery]LoanCancellationRefundGetRequest loanGetDataRequest)
        {
            if (ModelState.IsValid)
            {
                string firmid = generalUtility.DecryptPassword(loanGetDataRequest.FIRM_ID);
                string productid = generalUtility.DecryptPassword(loanGetDataRequest.Product_ID);
                string loanid = generalUtility.DecryptPassword(loanGetDataRequest.LOAN_ID);
                string BranchID1 = generalUtility.DecryptPassword(loanGetDataRequest.BranchID);
                string InputData1 = generalUtility.DecryptPassword(loanGetDataRequest.InputData);
                int firmid1 = Convert.ToInt32(firmid);
                int productid1 = Convert.ToInt32(productid);
                int BranchID2 = Convert.ToInt32(BranchID1);
                string Uri = appConfiguration.BaseUrlGen + "v1/DisbursementCancel/getLoanCancelRefundDetailsForApproval?FIRM_ID=" + firmid + "&PRODUCT_ID=" + productid + "&LOAN_ID=" + loanid + "&BranchID=" + BranchID1 + "&InputData=" + InputData1+"";
                //LoanCancellationRefundGetResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<LoanCancellationRefundGetResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPost("getLoanCancelRefundApprovalDtl")]
        public ActionResult<EncryptedResponse> getLoanCancelRefundApprovalDtl([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/DisbursementCancel/getLoanCancelRefundApprovalDtl";
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);

                return Ok(response);

            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        //100716 subin k 
        [HttpPost("PostDDupate")]
        public ActionResult<DDUpdateGetResponse> DDupdatepost([FromBody] EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlTW + "/v1/Disbursement/DDUpdateGet";
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);

            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("DDupdatepostConfirm")]
        public ActionResult<DDupdatePostResponse> DDupdatepostConfirm([FromBody] EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlTW + "/v1/Disbursement/DDUpdatePost";
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);

            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("DDPaymentViewer")]
        public ActionResult<DDPaymentViewerResponse> DDPaymentViewer([FromBody] EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlTW + "/v1/Disbursement/DDPaymentViewer";
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);

            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("DDApprovalDashboard")]
        public ActionResult<DDApprovalDashboardResponse> DDApprovalDashboard([FromBody] EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlTW + "/v1/Disbursement/DDApprovalDashboard";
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
