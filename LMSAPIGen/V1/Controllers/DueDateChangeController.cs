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
    [Route("api/v1/DueDateChange")]
    [ApiController]
    public class DueDateChangeController : Controller
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();
        EncryptedResponse nwresponse = new EncryptedResponse();

        [HttpPost]
        public ActionResult<DueDateChangeResponse> Post([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/DueDateChange";
                //DueDateChangeResponse response = generalUtility.InvokePostHttpClient<DueDateChangeResponse, DueDateChangeRequest>(dueDateChangeRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getEMIDay")]
        public ActionResult<DueDateChangeResponse> Get([FromQuery]EMIDayGetRequest eMIDayGetRequest)
        {
            if (ModelState.IsValid)
            {
                string firmid = generalUtility.DecryptPassword(eMIDayGetRequest.FIRM_ID);
                string productid = generalUtility.DecryptPassword(eMIDayGetRequest.Product_ID);
                string loanid = generalUtility.DecryptPassword(eMIDayGetRequest.Loan_ID);
                int firmid1 = Convert.ToInt32(firmid);
                int productid1 = Convert.ToInt32(productid);
                string Uri = appConfiguration.BaseUrlGen + "v1/DueDateChange/getEMIDay?FIRM_ID=" + firmid1 + "&Product_ID=" + productid1 + "&Loan_ID=" + loanid + "";
                //DueDateChangeResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<DueDateChangeResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("DueDateChangeGapDays")]
        public ActionResult<DueDateChangeGapDaysResponse> DueDateChangeGapDays([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/DueDateChange/DueDateChangeGapDays";
                //DueDateChangeGapDaysResponse response = generalUtility.InvokePostHttpClient<DueDateChangeGapDaysResponse, DueDateChangeGapDaysRequest>(dueDateChangeRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("DueDateChangeGetApproval")]
        public ActionResult<DueDateChangeGetApprovalResposponse> DueDateChangeGetApproval([FromQuery]DueDateChangeGetApprovalRequest request)
        {
            if (ModelState.IsValid)
            {
                string firmid = generalUtility.DecryptPassword(request.firm_id);
                string productid = generalUtility.DecryptPassword(request.product_id);
                string branchid = generalUtility.DecryptPassword(request.branch_id);
                string userid = generalUtility.DecryptPassword(request.User_id);
                string loanid = generalUtility.DecryptPassword(request.loan_id);
                int firmid1 = Convert.ToInt32(firmid);
                int productid1 = Convert.ToInt32(productid);
                int branchid1 = Convert.ToInt32(branchid);
                string Uri = appConfiguration.BaseUrlGen + "v1/DueDateChange/DueDateChangeGetApproval?firm_id=" + firmid1 + "&product_id=" + productid1 + "&branch_id=" + branchid1 + "&User_id=" + userid + "&loan_id=" + loanid + "";
                //DueDateChangeGetApprovalResposponse response = generalUtility.InvokeGetHttpClientWithoutRequest<DueDateChangeGetApprovalResposponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("DueDateChangePost")]
        public ActionResult<DueDateChangePostResponse> DueDateChangePost([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
               // string Uri = " http://localhost:56069/api/v1/DueDateChange/DueDateChangePost";
                string Uri = appConfiguration.BaseUrlGen + "v1/DueDateChange/DueDateChangePost";
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("GetDueDateChangeCancelRequest")]
        public ActionResult<DueDateChangeGetApprovalResposponse> GetDueDateChangeCancelRequest([FromQuery]DueDateChangeGetApprovalRequest request)
        {
            if (ModelState.IsValid)
            {
                string firmid = generalUtility.DecryptPassword(request.firm_id);
                string productid = generalUtility.DecryptPassword(request.product_id);
                string branchid = generalUtility.DecryptPassword(request.branch_id);
                string userid = generalUtility.DecryptPassword(request.User_id);
                string loanid = generalUtility.DecryptPassword(request.loan_id);
                int firmid1 = Convert.ToInt32(firmid);
                int productid1 = Convert.ToInt32(productid);
                int branchid1 = Convert.ToInt32(branchid);
                string Uri = appConfiguration.BaseUrlGen + "v1/DueDateChange/GetDueDateChangeCancelRequest?firm_id=" + firmid1 + "&product_id=" + productid1 + "&branch_id=" + branchid1 + "&User_id=" + userid + "&loan_id=" + loanid + "";
                //DueDateChangeGetApprovalResposponse response = generalUtility.InvokeGetHttpClientWithoutRequest<DueDateChangeGetApprovalResposponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("GetDueDateChangeCancelApproval")]
        public ActionResult<DueDateChangeGetApprovalResposponse> GetDueDateChangeCancelApproval([FromQuery]DueDateChangeGetApprovalRequest request)
        {
            if (ModelState.IsValid)
            {
                string firmid = generalUtility.DecryptPassword(request.firm_id);
                string productid = generalUtility.DecryptPassword(request.product_id);
                string branchid = generalUtility.DecryptPassword(request.branch_id);
                string userid = generalUtility.DecryptPassword(request.User_id);
                string loanid = generalUtility.DecryptPassword(request.loan_id);
                int firmid1 = Convert.ToInt32(firmid);
                int productid1 = Convert.ToInt32(productid);
                int branchid1 = Convert.ToInt32(branchid);
                string Uri = appConfiguration.BaseUrlGen + "v1/DueDateChange/GetDueDateChangeCancelApproval?firm_id=" + firmid1 + "&product_id=" + productid1 + "&branch_id=" + branchid1 + "&User_id=" + userid + "&loan_id=" + loanid + "";
                //DueDateChangeGetApprovalResposponse response = generalUtility.InvokeGetHttpClientWithoutRequest<DueDateChangeGetApprovalResposponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("DueDateChangeGapDaysInterest")]
        public ActionResult<DueDateChangeGapDaysResponse> DueDateChangeGapDaysInterest([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/DueDateChange/DueDateChangeGapDaysInterest";
                //DueDateChangeGapDaysResponse response = generalUtility.InvokePostHttpClient<DueDateChangeGapDaysResponse, DueDateChangeGapDaysRequest>(dueDateChangeRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("DueDateChangeGapDaysInterestDate")]
        public ActionResult<DueDateChangeGapDaysInterestResponse> DueDateChangeGapDaysInterestDate([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/DueDateChange/DueDateChangeGapDaysInterestDate";
                //DueDateChangeGapDaysInterestResponse response = generalUtility.InvokePostHttpClient<DueDateChangeGapDaysInterestResponse, DueDateChangeGapDaysRequest>(dueDateChangeRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPost("BulkDueDateChangePost")]
        public ActionResult<BlkDueDateChangePostResponse> BulkDueDateChangePost([FromBody]BlkDueDateChangePostRequest Request)
        {
            if (ModelState.IsValid)
            {
                //string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/DueDateChange/BulkDueDateChangePost";
                BlkDueDateChangePostResponse response = generalUtility.InvokePostHttpClient<BlkDueDateChangePostResponse, BlkDueDateChangePostRequest>(Request, Uri);
                //EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);



            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPost("XlcheckDueDateBulkUpload")]
        public ActionResult<xlDueDateBulkUploadResponse> XlcheckDueDateBulkUpload([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/DueDateChange/xlcheckDueDateBulkUpload";
                //xlDueDateBulkUploadResponse response = generalUtility.InvokePostHttpClient<xlDueDateBulkUploadResponse, xlDueDateBulkUploadRequest>(Request, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);


            }
            else
            {
                return BadRequest(ModelState);
            }
        }



        //[HttpPost("chargeseperately")]
        //public ActionResult<DueDateChangeGapDaysResponse> chargeseperately([FromBody]EncryptedRequest Request)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        string str = Request.inputdata;
        //        string Uri = appConfiguration.BaseUrlGen + "v1/DueDateChange/chargeseperately";
        //        //DueDateChangeGapDaysResponse response = generalUtility.InvokePostHttpClient<DueDateChangeGapDaysResponse, DueDateChangeGapDaysRequest>(dueDateChangeRequest, Uri);
        //        EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
        //        return Ok(response);
        //    }
        //    else
        //    {
        //        return BadRequest(ModelState);
        //    }
        //}
        //[HttpPost("capitalize")]
        //public ActionResult<DueDateChangeGapDaysInterestResponse> capitalize([FromBody]EncryptedRequest Request)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        string str = Request.inputdata;
        //        string Uri = appConfiguration.BaseUrlGen + "v1/DueDateChange/capitalize";
        //        //DueDateChangeGapDaysInterestResponse response = generalUtility.InvokePostHttpClient<DueDateChangeGapDaysInterestResponse, DueDateChangeGapDaysRequest>(dueDateChangeRequest, Uri);
        //        EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
        //        return Ok(response);
        //    }
        //    else
        //    {
        //        return BadRequest(ModelState);
        //    }
        //}



        //[HttpPost("adjustschedule")]
        //public ActionResult<DueDateChangePostResponse> adjustschedule([FromBody]EncryptedRequest Request)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        string str = Request.inputdata;
        //        string Uri = appConfiguration.BaseUrlGen + "v1/DueDateChange/adjustschedule";
        //        //DueDateChangePostResponse response = generalUtility.InvokePostHttpClient<DueDateChangePostResponse, DueDateChangePostRequest>(dueDateChangeRequest, Uri);
        //        EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
        //        return Ok(response);
        //    }
        //    else
        //    {
        //        return BadRequest(ModelState);
        //    }
        //}
    }
}

