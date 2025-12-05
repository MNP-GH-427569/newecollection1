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
    [Route("api/v1/InstallmentCollection")]
    [ApiController]
    public class InstCollectionController : Controller
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();
        EncryptedResponse nwresponse = new EncryptedResponse();
        [HttpGet("getEmployeeName")]
        public ActionResult<EmployeeResponse> Get([FromQuery]EmployeeRequest employeeRequest)
        {
            if (ModelState.IsValid)
            {
                string userid = generalUtility.DecryptPassword(employeeRequest.USER_ID);
                string productid = generalUtility.DecryptPassword(employeeRequest.Product_ID);
                int productid1 = Convert.ToInt32(productid);
                string Uri = appConfiguration.BaseUrlGen + "v1/InstallmentCollection/getEmployeeName?USER_ID="+ userid + "&Product_ID="+ productid1 + "";
                //EmployeeResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<EmployeeResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getEmployeeName1")]
        public ActionResult<EmployeeResponse> getEmployeeName1([FromQuery]EmployeeRequest employeeRequest)
        {
            if (ModelState.IsValid)
            {
                string userid = generalUtility.DecryptPassword(employeeRequest.USER_ID);
                string productid = generalUtility.DecryptPassword(employeeRequest.Product_ID);
                int productid1 = Convert.ToInt32(productid);
                string Uri = appConfiguration.BaseUrlGen + "v1/InstallmentCollection/getEmployeeName1?USER_ID=" + userid + "&Product_ID=" + productid1 + "";
                //EmployeeResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<EmployeeResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getSearchData")]
        public ActionResult<CommonMasterReponse> Get(string firmID)
        {
            if (ModelState.IsValid)
            {
                string firmID1 = generalUtility.DecryptPassword(firmID);
                int firmID2 = Convert.ToInt32(firmID1);
                string Uri = appConfiguration.BaseUrlGen + "v1/InstallmentCollection/getSearchData?firmID=" + firmID2 + "";
                //CommonMasterReponse response = generalUtility.InvokeGetHttpClientWithoutRequest<CommonMasterReponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("GetDataFromSearch")]
        public ActionResult<CommonMasterReponse> GetDataFromSearch(string firmID)
        {
            if (ModelState.IsValid)
            {
                string firmID1 = generalUtility.DecryptPassword(firmID);
                int firmID2 = Convert.ToInt32(firmID1);
                string Uri = appConfiguration.BaseUrlGen + "v1/InstallmentCollection/GetDataFromSearch? firmID =" + firmID2 + "";
                //CommonMasterReponse response = generalUtility.InvokeGetHttpClientWithoutRequest<CommonMasterReponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getLoanData")]
        public ActionResult<InstCollectionResponse> Get([FromQuery]LoanSearchRequest loanSearchRequest, [FromQuery]GeneralRequest generalRequest)
        {
            if (ModelState.IsValid)
            {
                string searchtype = generalUtility.DecryptPassword(loanSearchRequest.SEARCH_TYPE);
                string searchdata = generalUtility.DecryptPassword(loanSearchRequest.SEARCH_DATA);
                string firmid = generalUtility.DecryptPassword(generalRequest.FIRM_ID);
                string productid = generalUtility.DecryptPassword(generalRequest.PRODUCT_ID);
                int firmid1 = Convert.ToInt32(firmid);
                int productid1 = Convert.ToInt32(productid);
                string Uri = appConfiguration.BaseUrlGen + "v1/InstallmentCollection/getLoanData?SEARCH_TYPE=" + searchtype + "&SEARCH_DATA=" + searchdata + "&FIRM_ID=" + firmid1 + "&PRODUCT_ID=" + productid1 + "";
                //InstCollectionResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<InstCollectionResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getDataOfLoan")]
        public ActionResult<InstCollectionResponse> getDataOfLoan([FromQuery]LoanSearchRequest loanSearchRequest, [FromQuery]GeneralRequest generalRequest)
        {
            if (ModelState.IsValid)
            {
                string searchtype = generalUtility.DecryptPassword(loanSearchRequest.SEARCH_TYPE);
                string searchdata = generalUtility.DecryptPassword(loanSearchRequest.SEARCH_DATA);
                string firmid = generalUtility.DecryptPassword(generalRequest.FIRM_ID);
                string productid = generalUtility.DecryptPassword(generalRequest.PRODUCT_ID);
                int firmid1 = Convert.ToInt32(firmid);
                int productid1 = Convert.ToInt32(productid);
                string Uri = appConfiguration.BaseUrlGen + "v1/InstallmentCollection/getDataOfLoan? SEARCH_TYPE =" + searchtype + "&SEARCH_DATA=" + searchdata + "&FIRM_ID=" + firmid1 + "&PRODUCT_ID=" + productid1 + "";
                //InstCollectionResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<InstCollectionResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getLoanDetails")]
        public ActionResult<InstCollectionResponse> Get([FromQuery]LoanDataRequest loanDataRequest)
        {
            if (ModelState.IsValid)
            {
                string firmid = generalUtility.DecryptPassword(loanDataRequest.FIRM_ID);
                string productid = generalUtility.DecryptPassword(loanDataRequest.Product_ID);
                string loanid = generalUtility.DecryptPassword(loanDataRequest.Loan_ID);
                int firmid1 = Convert.ToInt32(firmid);
                int productid1 = Convert.ToInt32(productid);
                string Uri = appConfiguration.BaseUrlGen + "v1/InstallmentCollection/getLoanDetails?FIRM_ID=" + firmid1 + "&Product_ID=" + productid1 + "&Loan_ID=" + loanid + "";
                //InstCollectionResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<InstCollectionResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getLoanDetails1")]
        public ActionResult<InstCollectionResponse> getLoanDetails1([FromQuery]LoanDataRequest loanDataRequest)
        {
            if (ModelState.IsValid)
            {
                string firmid = generalUtility.DecryptPassword(loanDataRequest.FIRM_ID);
                string productid = generalUtility.DecryptPassword(loanDataRequest.Product_ID);
                string loanid = generalUtility.DecryptPassword(loanDataRequest.Loan_ID);
                int firmid1 = Convert.ToInt32(firmid);
                int productid1 = Convert.ToInt32(productid);
                string Uri = appConfiguration.BaseUrlGen + "v1/InstallmentCollection/getLoanDetails1?FIRM_ID=" + firmid1 + "&Product_ID=" + productid1 + "&Loan_ID=" + loanid + "";
                //InstCollectionResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<InstCollectionResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getAccountDetails")]
        public ActionResult<AccountSearchResponse> Get([FromQuery]AccountSearchRequest accountSearchRequest)
        {
            if (ModelState.IsValid)
            {
                string accountno = generalUtility.DecryptPassword(accountSearchRequest.Account_No);
                int accountno1 = Convert.ToInt32(accountno);
                string Uri = appConfiguration.BaseUrlGen + "v1/InstallmentCollection/getAccountDetails?Account_No=" + accountno1 + "";
                //AccountSearchResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<AccountSearchResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getAccountDetails1")]
        public ActionResult<AccountSearchResponse> getAccountDetails1([FromQuery]AccountSearchRequest accountSearchRequest)
        {
            if (ModelState.IsValid)
            {
                string accountno = generalUtility.DecryptPassword(accountSearchRequest.Account_No);
                int accountno1 = Convert.ToInt32(accountno);
                string Uri = appConfiguration.BaseUrlGen + "v1/InstallmentCollection/getAccountDetails1?Account_No=" + accountno1 + "";
                //AccountSearchResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<AccountSearchResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getSubAccountDetails")]
        public ActionResult<SubAccountSearchResponse> Get([FromQuery]SubAccountSearchRequest subAccountSearchRequest)
        {
            if (ModelState.IsValid)
            {
                string firmid = generalUtility.DecryptPassword(subAccountSearchRequest.Firm_ID);
                string branchid = generalUtility.DecryptPassword(subAccountSearchRequest.Branch_ID);
                string accountno = generalUtility.DecryptPassword(subAccountSearchRequest.Account_No);
                int firmid1 = Convert.ToInt32(firmid);
                int branchid1 = Convert.ToInt32(branchid);
                int accountno1 = Convert.ToInt32(accountno);
                string Uri = appConfiguration.BaseUrlGen + "v1/InstallmentCollection/getSubAccountDetails?Firm_ID=" + firmid1 + "&Branch_ID=" + branchid1 + "&Account_No=" + accountno1 + "";
                //SubAccountSearchResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<SubAccountSearchResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost]
        public ActionResult<InstCollectionResponse> Post([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/InstallmentCollection";
                //InstCollectionResponse response = generalUtility.InvokePostHttpClient<InstCollectionResponse, InstCollectionRequest>(instCollectionRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getAccounts")]
        public ActionResult<AccountSearchResponse> Get()
        {
            if (ModelState.IsValid)
            {               
                string Uri = appConfiguration.BaseUrlGen + "v1/InstallmentCollection/getAccounts";
                //AccountSearchResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<AccountSearchResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getAccounts1")]
        public ActionResult<AccountSearchResponse> getAccounts1()
        {
            if (ModelState.IsValid)
            {
                string Uri = appConfiguration.BaseUrlGen + "v1/InstallmentCollection/getAccounts1";
                //AccountSearchResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<AccountSearchResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getLoanDataDetails")]
        public ActionResult<LoanSearchResponse> Get([FromQuery]LoanSearchRequest loanSearchRequest)
        {
            if (ModelState.IsValid)
            {
                string searchtype = generalUtility.DecryptPassword(loanSearchRequest.SEARCH_TYPE);
                string searchdata = generalUtility.DecryptPassword(loanSearchRequest.SEARCH_DATA);
                string firmid = generalUtility.DecryptPassword(loanSearchRequest.FIRM_ID);
                string productid = generalUtility.DecryptPassword(loanSearchRequest.PRODUCT_ID);
                int firmid1 = Convert.ToInt32(firmid);
                int productid1 = Convert.ToInt32(productid);
                string Uri = appConfiguration.BaseUrlGen + "v1/InstallmentCollection/getLoanDataDetails?SEARCH_TYPE=" + searchtype + "&SEARCH_DATA=" + searchdata + "&FIRM_ID=" + firmid1 + "&PRODUCT_ID=" + productid1 + "";
                //LoanSearchResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<LoanSearchResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("GetDetailsOfLoanData")]
        public ActionResult<LoanSearchResponse> GetDetailsOfLoanData([FromQuery]LoanSearchRequest loanSearchRequest)
        {
            if (ModelState.IsValid)
            {
                string searchtype = generalUtility.DecryptPassword(loanSearchRequest.SEARCH_TYPE);
                string searchdata = generalUtility.DecryptPassword(loanSearchRequest.SEARCH_DATA);
                string firmid = generalUtility.DecryptPassword(loanSearchRequest.FIRM_ID);
                string productid = generalUtility.DecryptPassword(loanSearchRequest.PRODUCT_ID);
                int firmid1 = Convert.ToInt32(firmid);
                int productid1 = Convert.ToInt32(productid);
                string Uri = appConfiguration.BaseUrlGen + "v1/InstallmentCollection/GetDetailsOfLoanData?SEARCH_TYPE=" + searchtype + "&SEARCH_DATA=" + searchdata + "&FIRM_ID=" + firmid1 + "&PRODUCT_ID=" + productid1 + "";
                //LoanSearchResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<LoanSearchResponse>(Uri, null);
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
