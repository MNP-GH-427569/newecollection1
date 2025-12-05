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
    [Route("api/v1/LoanRescheduling")]

    public class LoanReschedulingController : ControllerBase
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();
        EncryptedResponse nwresponse = new EncryptedResponse();

        [HttpGet("getLoanData")]
        public ActionResult<ReschedulingResponse> getLoanData([FromQuery]LoanSearchRequest loanSearchRequest)
        {
            if (ModelState.IsValid)
            {
                string searchtype = generalUtility.DecryptPassword(loanSearchRequest.SEARCH_TYPE);
                string searchdata = generalUtility.DecryptPassword(loanSearchRequest.SEARCH_DATA);
                string firmid = generalUtility.DecryptPassword(loanSearchRequest.FIRM_ID);
                string productid = generalUtility.DecryptPassword(loanSearchRequest.PRODUCT_ID);
                int firmid1 = Convert.ToInt32(firmid);
                int productid1 = Convert.ToInt32(productid);
                string Uri = appConfiguration.BaseUrlGen + "v1/LoanRescheduling/getLoanData?SEARCH_TYPE=" + searchtype + "&SEARCH_DATA=" + searchdata + "&FIRM_ID=" + firmid1 + "&PRODUCT_ID=" + productid1 + "";
                //ReschedulingResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<ReschedulingResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);

            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpGet("getRescheduledetails")]
        public ActionResult<ReschedulingResponse> getRescheduledetails([FromQuery]ReschedulingRequest reschedRequest)
        {
            if (ModelState.IsValid)
            {
                string firmid = generalUtility.DecryptPassword(reschedRequest.FIRM_ID);
                string branchid = generalUtility.DecryptPassword(reschedRequest.branch_id);
                string moduleid = generalUtility.DecryptPassword(reschedRequest.module_id);
                string inputdata1 = generalUtility.DecryptPassword(reschedRequest.inputdata);
                int firmid1 = Convert.ToInt32(firmid);
                int branchid1 = Convert.ToInt32(branchid);
                int moduleid1 = Convert.ToInt32(moduleid);
                string Uri = appConfiguration.BaseUrlGen + "v1/LoanRescheduling/getRescheduledetails?FIRM_ID=" + firmid1 + "&branch_id=" + branchid1 + "&module_id=" + moduleid1 + "&inputdata=" + inputdata1 + "";
                //ReschedulingResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<ReschedulingResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getRestructuringSchedule")]
        public ActionResult<ReschedulingResponse> getRestructuringSchedule([FromQuery]ReschedulingRequest reschedRequest)
        {
            if (ModelState.IsValid)
            {
                string firmid = generalUtility.DecryptPassword(reschedRequest.FIRM_ID);
                string branchid = generalUtility.DecryptPassword(reschedRequest.branch_id);
                string moduleid = generalUtility.DecryptPassword(reschedRequest.module_id);
                string inputdata1 = generalUtility.DecryptPassword(reschedRequest.inputdata);
                int firmid1 = Convert.ToInt32(firmid);
                int branchid1 = Convert.ToInt32(branchid);
                int moduleid1 = Convert.ToInt32(moduleid);
                string Uri = appConfiguration.BaseUrlGen + "v1/LoanRescheduling/getRestructuringSchedule?FIRM_ID=" + firmid1 + "&branch_id=" + branchid1 + "&module_id=" + moduleid1 + "&inputdata=" + inputdata1 + "";
                //ReschedulingResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<ReschedulingResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost]
        public ActionResult<ReschedulingResponse> Post([FromBody]EncryptedRequest Request)
        {

            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/LoanRescheduling";
                //ReschedulingResponse response = generalUtility.InvokePostHttpClient<ReschedulingResponse, ReschedulingInputRequest>(reschinputRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getLoansForApproval")]
        public ActionResult<ReschedulingResponse> getLoansForApproval()
        {
            if (ModelState.IsValid)
            {
                string Uri = appConfiguration.BaseUrlGen + "v1/LoanRescheduling/getLoansForApproval";
                //ReschedulingResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<ReschedulingResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getLoanDetailsForApproval")]
        public ActionResult<ReschedulingResponse> getLoanDetailsForApproval([FromQuery]ReschedulingGetRequest reschedRequest)
        {
            if (ModelState.IsValid)
            {
                string loanid = generalUtility.DecryptPassword(reschedRequest.loan_id);  
                string Uri = appConfiguration.BaseUrlGen + "v1/LoanRescheduling/getLoanDetailsForApproval?loan_id=" + loanid + "";
                //ReschedulingResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<ReschedulingResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("ReschedulingLoadDetails")]
        public ActionResult<LoadReschedulingResponse> ReschedulingLoadDetails([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/LoanRescheduling/ReschedulingLoadDetails";
                //LoadReschedulingResponse response = generalUtility.InvokePostHttpClient<LoadReschedulingResponse, GeneralRequest>(reschedRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }

        }
        [HttpGet("getRescheduledetailsForEntry")]
        public ActionResult<getRescheduledetailsForEntryResponse> getRescheduledetailsForEntry([FromQuery]getRescheduledetailsForEntryRequest request)
        {
            if (ModelState.IsValid)
            {
                string loanid = generalUtility.DecryptPassword(request.loan_id);
                string firmid = generalUtility.DecryptPassword(request.firm_id);
                string productid = generalUtility.DecryptPassword(request.product_id);
                string branchid = generalUtility.DecryptPassword(request.branch_id);
                int firmid1 = Convert.ToInt32(firmid);
                int productid1 = Convert.ToInt32(productid);
                int branchid1 = Convert.ToInt32(branchid);
                string Uri = appConfiguration.BaseUrlGen + "v1/LoanRescheduling/getRescheduledetailsForEntry?loan_id=" + loanid + "&firm_id=" + firmid1 + "&product_id=" + productid1 + "&branch_id=" + branchid1 + "";
                //getRescheduledetailsForEntryResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<getRescheduledetailsForEntryResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getReschedulecancelForEntry")]
        public ActionResult<getReschedulecancelForEntryResponse> getReschedulecancelForEntry([FromQuery]getReschedulecancelForEntryRequest request)
        {
            if (ModelState.IsValid)
            {
                string loanid = generalUtility.DecryptPassword(request.loan_id);
                string firmid = generalUtility.DecryptPassword(request.firm_id);
                string productid = generalUtility.DecryptPassword(request.product_id);
                string branchid = generalUtility.DecryptPassword(request.branch_id);
                int firmid1 = Convert.ToInt32(firmid);
                int productid1 = Convert.ToInt32(productid);
                int branchid1 = Convert.ToInt32(branchid);
                string Uri = appConfiguration.BaseUrlGen + "v1/LoanRescheduling/getReschedulecancelForEntry?loan_id=" + loanid + "&firm_id=" + firmid1 + "&product_id=" + productid1 + "&branch_id=" + branchid1 + "";
                //getReschedulecancelForEntryResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<getReschedulecancelForEntryResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getReschedulecancelForApproval")]
        public ActionResult<getReschedulecancelForEntryResponse> getReschedulecancelForApproval([FromQuery]getReschedulecancelForEntryRequest request)
        {
            if (ModelState.IsValid)
            {
                string loanid = generalUtility.DecryptPassword(request.loan_id);
                string firmid = generalUtility.DecryptPassword(request.firm_id);
                string productid = generalUtility.DecryptPassword(request.product_id);
                string branchid = generalUtility.DecryptPassword(request.branch_id);
                int firmid1 = Convert.ToInt32(firmid);
                int productid1 = Convert.ToInt32(productid);
                int branchid1 = Convert.ToInt32(branchid);
                string Uri = appConfiguration.BaseUrlGen + "v1/LoanRescheduling/getReschedulecancelForApproval?loan_id=" + loanid + "&firm_id=" + firmid1 + "&product_id=" + productid1 + "&branch_id=" + branchid1 + "";
                //getReschedulecancelForEntryResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<getReschedulecancelForEntryResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }



              [HttpPost("ReschedulingEmiLoadDetails")]
        public ActionResult<ReschedulingEmiLoadDtlResponse> ReschedulingEmiLoadDetails([FromBody] EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/LoanRescheduling/ReschedulingEmiLoadDetails";
                //LoadReschedulingResponse response = generalUtility.InvokePostHttpClient<LoadReschedulingResponse, GeneralRequest>(reschedRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }

        }
        [HttpPost("ReschedulingROILoadDetails")]
        public ActionResult<ReschedulingEmiLoadDtlResponse> ReschedulingROILoadDetails([FromBody] EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/LoanRescheduling/ReschedulingROILoadDetails";
                //LoadReschedulingResponse response = generalUtility.InvokePostHttpClient<LoadReschedulingResponse, GeneralRequest>(reschedRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }

        }
        [HttpGet("getEmiReschedulecancelForEntry")]
        public ActionResult<getEmiReschedulecancelForEntryResponse> getEmiReschedulecancelForEntry([FromQuery] getEmiReschedulecancelForEntryRequest request)
        {
            if (ModelState.IsValid)
            {
                string loanid = generalUtility.DecryptPassword(request.loan_id);
                string firmid = generalUtility.DecryptPassword(request.firm_id);
                string productid = generalUtility.DecryptPassword(request.product_id);
                string branchid = generalUtility.DecryptPassword(request.branch_id);
                int firmid1 = Convert.ToInt32(firmid);
                int productid1 = Convert.ToInt32(productid);
                int branchid1 = Convert.ToInt32(branchid);
                string Uri = appConfiguration.BaseUrlGen + "v1/LoanRescheduling/getEmiReschedulecancelForEntry?loan_id=" + loanid + "&firm_id=" + firmid1 + "&product_id=" + productid1 + "&branch_id=" + branchid1 + "";
                //getReschedulecancelForEntryResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<getReschedulecancelForEntryResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getROIReschedulecancelForEntry")]
        public ActionResult<getROIReschedulecancelForEntryResponse> getROIReschedulecancelForEntry([FromQuery] getROIReschedulecancelForEntryRequest request)
        {
            if (ModelState.IsValid)
            {
                string loanid = generalUtility.DecryptPassword(request.loan_id);
                string firmid = generalUtility.DecryptPassword(request.firm_id);
                string productid = generalUtility.DecryptPassword(request.product_id);
                string branchid = generalUtility.DecryptPassword(request.branch_id);
                int firmid1 = Convert.ToInt32(firmid);
                int productid1 = Convert.ToInt32(productid);
                int branchid1 = Convert.ToInt32(branchid);
                string Uri = appConfiguration.BaseUrlGen + "v1/LoanRescheduling/getROIReschedulecancelForEntry?loan_id=" + loanid + "&firm_id=" + firmid1 + "&product_id=" + productid1 + "&branch_id=" + branchid1 + "";
                //getReschedulecancelForEntryResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<getReschedulecancelForEntryResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getEmiRescheduledetailsForEntry")]
        public ActionResult<getEmiRescheduledetailsForEntryResponse> getEmiRescheduledetailsForEntry([FromQuery] getEmiRescheduledetailsForEntryRequest request)
        {
            if (ModelState.IsValid)
            {
                string loanid = generalUtility.DecryptPassword(request.loan_id);
                string firmid = generalUtility.DecryptPassword(request.firm_id);
                string productid = generalUtility.DecryptPassword(request.product_id);
                string branchid = generalUtility.DecryptPassword(request.branch_id);
                int firmid1 = Convert.ToInt32(firmid);
                int productid1 = Convert.ToInt32(productid);
                int branchid1 = Convert.ToInt32(branchid);
                string Uri = appConfiguration.BaseUrlGen + "v1/LoanRescheduling/getEmiRescheduledetailsForEntry?loan_id=" + loanid + "&firm_id=" + firmid1 + "&product_id=" + productid1 + "&branch_id=" + branchid1 + "";
                //getRescheduledetailsForEntryResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<getRescheduledetailsForEntryResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getROIRescheduledetailsForEntry")]
        public ActionResult<getROIRescheduledetailsForEntryResponse> getROIRescheduledetailsForEntry([FromQuery] getROIRescheduledetailsForEntryRequest request)
        {
            if (ModelState.IsValid)
            {
                string loanid = generalUtility.DecryptPassword(request.loan_id);
                string firmid = generalUtility.DecryptPassword(request.firm_id);
                string productid = generalUtility.DecryptPassword(request.product_id);
                string branchid = generalUtility.DecryptPassword(request.branch_id);
                int firmid1 = Convert.ToInt32(firmid);
                int productid1 = Convert.ToInt32(productid);
                int branchid1 = Convert.ToInt32(branchid);
                string Uri = appConfiguration.BaseUrlGen + "v1/LoanRescheduling/getROIRescheduledetailsForEntry?loan_id=" + loanid + "&firm_id=" + firmid1 + "&product_id=" + productid1 + "&branch_id=" + branchid1 + "";
                //getRescheduledetailsForEntryResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<getRescheduledetailsForEntryResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("EmiLoanRescheduling")]
        public ActionResult<EmiReschedulingResponse> EmiloanRescheduling([FromBody] EncryptedRequest Request)
        {

            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/LoanRescheduling/EmiLoanRescheduling";
                //ReschedulingResponse response = generalUtility.InvokePostHttpClient<ReschedulingResponse, ReschedulingInputRequest>(reschinputRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("ROILoanRescheduling")]
        public ActionResult<ROIReschedulingResponse> RoiloanRescheduling([FromBody] EncryptedRequest Request)
        {

            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/LoanRescheduling/ROILoanRescheduling";
                //ReschedulingResponse response = generalUtility.InvokePostHttpClient<ReschedulingResponse, ReschedulingInputRequest>(reschinputRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getEmiRescheduledetails")]
        public ActionResult<EmiReschedulingResponse> getEmiRescheduledetails([FromQuery] EmiReschedulingRequest reschedRequest)
        {
            if (ModelState.IsValid)
            {
                string firmid = generalUtility.DecryptPassword(reschedRequest.FIRM_ID);
                string branchid = generalUtility.DecryptPassword(reschedRequest.branch_id);
                string moduleid = generalUtility.DecryptPassword(reschedRequest.module_id);
                string inputdata1 = generalUtility.DecryptPassword(reschedRequest.inputdata);
                int firmid1 = Convert.ToInt32(firmid);
                int branchid1 = Convert.ToInt32(branchid);
                int moduleid1 = Convert.ToInt32(moduleid);
                string Uri = appConfiguration.BaseUrlGen + "v1/LoanRescheduling/getEmiRescheduledetails?FIRM_ID=" + firmid1 + "&branch_id=" + branchid1 + "&module_id=" + moduleid1 + "&inputdata=" + inputdata1 + "";
                //ReschedulingResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<ReschedulingResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getROIRescheduledetails")]
        public ActionResult<ROIReschedulingResponse> getROIRescheduledetails([FromQuery] ROIReschedulingRequest reschedRequest)
        {
            if (ModelState.IsValid)
            {
                string firmid = generalUtility.DecryptPassword(reschedRequest.FIRM_ID);
                string branchid = generalUtility.DecryptPassword(reschedRequest.branch_id);
                string moduleid = generalUtility.DecryptPassword(reschedRequest.module_id);
                string inputdata1 = generalUtility.DecryptPassword(reschedRequest.inputdata);
                int firmid1 = Convert.ToInt32(firmid);
                int branchid1 = Convert.ToInt32(branchid);
                int moduleid1 = Convert.ToInt32(moduleid);
                string Uri = appConfiguration.BaseUrlGen + "v1/LoanRescheduling/getROIRescheduledetails?FIRM_ID=" + firmid1 + "&branch_id=" + branchid1 + "&module_id=" + moduleid1 + "&inputdata=" + inputdata1 + "";
                //ReschedulingResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<ReschedulingResponse>(Uri, null);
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
