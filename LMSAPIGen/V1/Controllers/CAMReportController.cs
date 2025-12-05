using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using LMSAPIGen.V1.Models.Response;
using LMSAPIGen.V1.Models.Properties;
using LMSAPIGen.V1.Models.Request;
using LMSAPIGen.V1.Utilities;
using System;

namespace LMSAPIGen.V1.Controllers
{
    [TokenValidator]
    [Produces("application/json")]
    [Route("api/v1/CAMReport")]
    //[ApiController]
    public class CAMReportController : Controller
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();

        [HttpPost("LoanTrackDetails")]
        public ActionResult<CAMReportResponse> PostLoanTrackDtls([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/CAMReport/LoanTrackDetails";
                //CAMReportResponse response = generalUtility.InvokePostHttpClient<CAMReportResponse, LoanTrackDtlRequest>(lntrackRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("NetWorthDetails")]
        public ActionResult<CAMReportResponse> PostNetWorthDtls([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/CAMReport/NetWorthDetails";
                //CAMReportResponse response = generalUtility.InvokePostHttpClient<CAMReportResponse, NetWorthDtlRequest>(networthRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("ITRDetails")]
        public ActionResult<CAMReportResponse> PostITRDtls([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/CAMReport/ITRDetails";
                //CAMReportResponse response = generalUtility.InvokePostHttpClient<CAMReportResponse, ITRDtlRequest>(itrRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("LegalDetails")]
        public ActionResult<CAMReportResponse> PostLegalDtls([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/CAMReport/LegalDetails";
                //CAMReportResponse response = generalUtility.InvokePostHttpClient<CAMReportResponse, LegalDtlRequest>(legalRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("CollSecurityDetails")]
        public ActionResult<CAMReportResponse> PostCollSecurityDtls([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/CAMReport/CollSecurityDetails";
                //CAMReportResponse response = generalUtility.InvokePostHttpClient<CAMReportResponse, CollSecDtlRequest>(collsecRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("BusinessProfileDetails")]
        public ActionResult<CAMReportResponse> PostBusiProfileDtls([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/CAMReport/BusinessProfileDetails";
                //CAMReportResponse response = generalUtility.InvokePostHttpClient<CAMReportResponse, BusiProfileDtlRequest>(busprofRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("FinancialDetails")]
        public ActionResult<CAMReportResponse> PostFinancialDtls([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/CAMReport/FinancialDetails";
                //CAMReportResponse response = generalUtility.InvokePostHttpClient<CAMReportResponse, FinancialDtlRequest>(findtlRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("CustomerProfile")]
        public ActionResult<CAMReportResponse> PostCustomerProfile([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/CAMReport/CustomerProfile";
                //CAMReportResponse response = generalUtility.InvokePostHttpClient<CAMReportResponse, CustomerProfileDtlRequest>(custprofdtlRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("GetCollSecDetails")]
        public ActionResult<CollateralSecResponse> Get([FromQuery]CollateralSecurity collateralSecurity)
        {
            EncryptedResponse nwresponse = new EncryptedResponse();
            if (ModelState.IsValid)
            {
                string productid = generalUtility.DecryptPassword(collateralSecurity.PRODUCT_ID);
                string applicationid = generalUtility.DecryptPassword(collateralSecurity.APPLICATION_ID);
                string statusid = generalUtility.DecryptPassword(collateralSecurity.status_id);
                string Uri = appConfiguration.BaseUrlGen + "v1/CAMReport/GetCollSecDetails?Product_ID=" + Convert.ToInt32(productid) + "&APPLICATION_ID=" + Convert.ToInt32(applicationid) + "&status_id" + Convert.ToInt32(statusid) + "";
                //CollateralSecResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<CollateralSecResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpGet("GetLoanTrackDetails")]
        public ActionResult<LoanTrackDtlResponse> GetLoanTrack([FromQuery]LoanTrackDetail loanTrackDetail)
        {
            EncryptedResponse nwresponse = new EncryptedResponse();
            if (ModelState.IsValid)
            {
                string productid = generalUtility.DecryptPassword(loanTrackDetail.PRODUCT_ID);
                string applicationid = generalUtility.DecryptPassword(loanTrackDetail.APPLICATION_ID);
                string Uri = appConfiguration.BaseUrlGen + "v1/CAMReport/GetLoanTrackDetails?Product_ID=" + Convert.ToInt32(productid) + "&APPLICATION_ID=" + Convert.ToInt32(applicationid) + "";
                //LoanTrackDtlResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<LoanTrackDtlResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("GetNetWorthDetails")]
        public ActionResult<NetWorthDtlResponse> GetNetWorth([FromQuery]LoanTrackDetail loanTrackDetail)
        {
            EncryptedResponse nwresponse = new EncryptedResponse();
            if (ModelState.IsValid)
            {
                string productid = generalUtility.DecryptPassword(loanTrackDetail.PRODUCT_ID);
                string applicationid = generalUtility.DecryptPassword(loanTrackDetail.APPLICATION_ID);
                string Uri = appConfiguration.BaseUrlGen + "v1/CAMReport/GetNetWorthDetails?Product_ID=" + Convert.ToInt32(productid) + "&APPLICATION_ID=" + Convert.ToInt32(applicationid) + "";
                //NetWorthDtlResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<NetWorthDtlResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("GetITRDetails")]
        public ActionResult<ITRDtlsResponse> GetITR([FromQuery]LoanTrackDetail loanTrackDetail)
        {
            EncryptedResponse nwresponse = new EncryptedResponse();
            if (ModelState.IsValid)
            {
                string productid = generalUtility.DecryptPassword(loanTrackDetail.PRODUCT_ID);
                string applicationid = generalUtility.DecryptPassword(loanTrackDetail.APPLICATION_ID);
                string Uri = appConfiguration.BaseUrlGen + "v1/CAMReport/GetITRDetails?Product_ID=" + Convert.ToInt32(productid) + "&APPLICATION_ID=" + Convert.ToInt32(applicationid) + "";
                //ITRDtlsResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<ITRDtlsResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("GetLegalDetails")]
        public ActionResult<LegalDtlResponse> GetLegal([FromQuery]LoanTrackDetail loanTrackDetail)
        {
            EncryptedResponse nwresponse = new EncryptedResponse();
            if (ModelState.IsValid)
            {
                string productid = generalUtility.DecryptPassword(loanTrackDetail.PRODUCT_ID);
                string applicationid = generalUtility.DecryptPassword(loanTrackDetail.APPLICATION_ID);
                string Uri = appConfiguration.BaseUrlGen + "v1/CAMReport/GetLegalDetails?Product_ID=" + Convert.ToInt32(productid) + "&APPLICATION_ID=" + Convert.ToInt32(applicationid) + "";
                //LegalDtlResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<LegalDtlResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("GetBusiProfileDetails")]
        public ActionResult<BusiProfileResponse> GetBusiProfileDtls([FromQuery]LoanTrackDetail loanTrackDetail)
        {
            EncryptedResponse nwresponse = new EncryptedResponse();
            if (ModelState.IsValid)
            {
                string productid = generalUtility.DecryptPassword(loanTrackDetail.PRODUCT_ID);
                string applicationid = generalUtility.DecryptPassword(loanTrackDetail.APPLICATION_ID);
                string Uri = appConfiguration.BaseUrlGen + "v1/CAMReport/GetBusiProfileDetails?Product_ID=" + Convert.ToInt32(productid) + "&APPLICATION_ID=" + Convert.ToInt32(applicationid) + "";
                //BusiProfileResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<BusiProfileResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("GetFinancialDetails")]
        public ActionResult<FinancialDataResponse> GetFinancial([FromQuery]LoanTrackDetail loanTrackDetail)
        {
            EncryptedResponse nwresponse = new EncryptedResponse();
            if (ModelState.IsValid)
            {
                string productid = generalUtility.DecryptPassword(loanTrackDetail.PRODUCT_ID);
                string applicationid = generalUtility.DecryptPassword(loanTrackDetail.APPLICATION_ID);
                string Uri = appConfiguration.BaseUrlGen + "v1/CAMReport/GetFinancialDetails?Product_ID=" + Convert.ToInt32(productid) + "&APPLICATION_ID=" + Convert.ToInt32(applicationid) + "";
                //FinancialDataResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<FinancialDataResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }


        [HttpGet("GetCAMReportDtls")]
        public ActionResult<CAMReportResponse> Get([FromQuery]CAMReportRequest1 camdtlRequest)
        {
            EncryptedResponse nwresponse = new EncryptedResponse();
            if (ModelState.IsValid)
            {
                string firmid = generalUtility.DecryptPassword(camdtlRequest.FIRM_ID);
                string productid = generalUtility.DecryptPassword(camdtlRequest.Product_ID);
                string applicationid = generalUtility.DecryptPassword(camdtlRequest.APPLICATION_ID);
                string Uri = appConfiguration.BaseUrlGen + "v1/CAMReport/GetCAMReportDtls?FIRM_ID=" + Convert.ToInt32(firmid) + "&Product_ID=" + Convert.ToInt32(productid) + "&APPLICATION_ID=" + Convert.ToInt32(applicationid) + "";
                //CAMReportResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<CAMReportResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPost("GetCAMReportDtls")]//temp customer
        public ActionResult<CAMReportResponse> GetData([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/CAMReport/GetCAMReportDtls";
                //CAMReportResponse response = generalUtility.InvokePostHttpClient<CAMReportResponse, CAMReportRequest>(camdtlRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("GetCustomerAccountDtls")]
        public ActionResult<CustomerAccountResponse> GetData1([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/CAMReport/GetCustomerAccountDtls";
                //CustomerAccountResponse response = generalUtility.InvokePostHttpClient<CustomerAccountResponse, CustomerAccountRequest>(ObjRequest, Uri);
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