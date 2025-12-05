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
    [Route("api/v1/DDFRepaymentSchedule")]
    public class DDFRepaymentScheduleController : Controller
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();
        EncryptedResponse nwresponse = new EncryptedResponse();

        [HttpGet("getDDFLoanData")]
        public ActionResult<DDFRepaymentResponse> getLoanData([FromQuery]DDFRepaymentRequest loanSearchRequest)
        {
            if (ModelState.IsValid)
            {
                string loanid = generalUtility.DecryptPassword(loanSearchRequest.Loan_Id);
                string firmid = generalUtility.DecryptPassword(loanSearchRequest.FIRM_ID);
                string product = generalUtility.DecryptPassword(loanSearchRequest.PRODUCT_ID);

                int firmid1 = Convert.ToInt32(firmid);
                int product1 = Convert.ToInt32(product);
                string Uri = appConfiguration.BaseUrlGen + "v1/DDFRepaymentSchedule/getDDFLoanData?Loan_Id=" + loanid + "&FIRM_ID=" + firmid1 + "&PRODUCT_ID=" + product1 + "";
                //DDFRepaymentResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<DDFRepaymentResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpGet("GetDDFRepaymentSchedule")]
        public ActionResult<GetDDFRepaymentScheduleResponse> getDDFRepaymentSchedule([FromQuery]GetDDFRepaymentScheduleRequest Request)
        {
            if (ModelState.IsValid)
            {
                string loanid = generalUtility.DecryptPassword(Request.Loan_Id);
                string roi = generalUtility.DecryptPassword(Request.ROI);
                decimal roi1 = Convert.ToDecimal(roi);
                string Uri = appConfiguration.BaseUrlGen + "v1/DDFRepaymentSchedule/GetDDFRepaymentSchedule?Loan_Id=" + loanid + "&ROI=" + roi1 + "";
                //GetDDFRepaymentScheduleResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<GetDDFRepaymentScheduleResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpGet("getDDFAllLoanData")]
        public ActionResult<GetDDFgetAllLoanResponse> getAllLoanData([FromQuery]GetDDFgetAllLoanRequest loanSearchRequest)
        {
            if (ModelState.IsValid)
            {
                string loanid = generalUtility.DecryptPassword(loanSearchRequest.Loan_Id);
                string firmid = generalUtility.DecryptPassword(loanSearchRequest.FIRM_ID);
                string product = generalUtility.DecryptPassword(loanSearchRequest.PRODUCT_ID);
                int firmid1 = Convert.ToInt32(firmid);
                int product1 = Convert.ToInt32(product);

                string Uri = appConfiguration.BaseUrlGen + "v1/DDFRepaymentSchedule/getDDFAllLoanData?Loan_Id=" + loanid + "&FIRM_ID=" + firmid1 + "&PRODUCT_ID=" + product1 + "";
                //string Uri = "https://mafiltest.mactech.net.in/CommonLms_TW_TEST2/api/v1/DDFRepaymentSchedule/getDDFAllLoanData?Loan_Id=" + loanSearchRequest.Loan_Id + " &FIRM_ID=" + loanSearchRequest.FIRM_ID + "&PRODUCT_ID=" + loanSearchRequest.PRODUCT_ID + "";

                //GetDDFgetAllLoanResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<GetDDFgetAllLoanResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }


        [HttpGet("GetDDFExistingRepayment")]
        public ActionResult<DDFExistingRepaymentResponse> GetDDFExistingRepayment([FromQuery]DDFExistingRepaymentRequest loanSearchRequest)
        {
            if (ModelState.IsValid)
            {
                string loanid = generalUtility.DecryptPassword(loanSearchRequest.Loan_Id);

                string Uri = appConfiguration.BaseUrlGen + "v1/DDFRepaymentSchedule/GetDDFExistingRepayment?Loan_Id=" + loanid + "";
                //DDFExistingRepaymentResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<DDFExistingRepaymentResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("xlcheckBulkUpload")]
        public ActionResult<xlBulkUploadResponse> xlcheckBulkUpload([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/DDFRepaymentSchedule/xlcheckBulkUpload";
                //xlBulkUploadResponse response = generalUtility.InvokePostHttpClient<xlBulkUploadResponse, xlBulkUploadRequest>(xlRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("ddfBulkUpload")]
        public ActionResult<ddfBulkUploadResponse> ddfBulkUpload([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/DDFRepaymentSchedule/ddfBulkUpload";
                //ddfBulkUploadResponse response = generalUtility.InvokePostHttpClient<ddfBulkUploadResponse, ddfBulkUploadRequest>(bulkRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpGet("GetDDFdetails")]
        public ActionResult<GetDDFResponse> GetDDFdetails([FromQuery]GetDDFRequest Request)
        {
            if (ModelState.IsValid)
            {
                string fromdate = generalUtility.DecryptPassword(Request.From_date);
                string todate = generalUtility.DecryptPassword(Request.To_date);
                string partnername = generalUtility.DecryptPassword(Request.partner_name);
                string Flag = generalUtility.DecryptPassword(Request.flag);
                int flag1 = Convert.ToInt32(Flag);

                string Uri = appConfiguration.BaseUrlGen + "v1/DDFRepaymentSchedule/GetDDFdetails?From_date="+fromdate+"&To_date="+todate+"&partner_name="+partnername+"&flag="+ flag1 + "";
                //GetDDFResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<GetDDFResponse>(Uri, null);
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
