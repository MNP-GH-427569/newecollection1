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
    [Route("api/v1/Collection1")]
    [ApiController]
    public class Collection1Controller : Controller
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();
        [HttpPost]
        public ActionResult<CollectionResponse> Post([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/Collection1";
                //CollectionResponse response = generalUtility.InvokePostHttpClient<CollectionResponse, CollectionRequest>(collectionRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("SettlementPost")]
        public ActionResult<CollectionResponse> SettlementPost([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/Collection1/SettlementPost";
                //CollectionResponse response = generalUtility.InvokePostHttpClient<CollectionResponse, SettlementRequest>(settlementRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("SettlementSavePost")]
        public ActionResult<CollectionResponse> SettlementSavePost([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/Collection1/SettlementSavePost";
                //CollectionResponse response = generalUtility.InvokePostHttpClient<CollectionResponse, SettlementSaveRequest>(settlementRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("SettlementSavePost1")]
        public ActionResult<CollectionResponse> SettlementSavePost1([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/Collection1/SettlementSavePost1";
                //CollectionResponse response = generalUtility.InvokePostHttpClient<CollectionResponse, SettlementSaveRequest1>(settlementRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("GetSettlementDtlForApproval")]
        public ActionResult<CollectionGetApprovalResponse> GetSettlementDtlForApproval([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/Collection1/GetSettlementDtlForApproval";
                //CollectionGetApprovalResponse response = generalUtility.InvokePostHttpClient<CollectionGetApprovalResponse, settlementApprovalgetRequest>(loanGetDataRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("SettlementDtlApprovalPost")]
        public ActionResult<CollectionApprovalResponse> SettlementDtlApprovalPost([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/Collection1/SettlementDtlApprovalPost";
                //CollectionApprovalResponse response = generalUtility.InvokePostHttpClient<CollectionApprovalResponse, settlementApprovalRequest>(loanGetDataRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("SettlementDtlApprovalPost1")]
        public ActionResult<CollectionApprovalResponse> SettlementDtlApprovalPost1([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/Collection1/SettlementDtlApprovalPost1";
                // CollectionApprovalResponse response = generalUtility.InvokePostHttpClient<CollectionApprovalResponse, settlementApprovalRequest1>(loanGetDataRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getLoanDetail")]
        public ActionResult<LoanDetailsResponse> Getdtl([FromQuery]LoanGetDataRequest loanGetDataRequest)
        {
            EncryptedResponse nwresponse = new EncryptedResponse();
            if (ModelState.IsValid)
            {
                string loanid = generalUtility.DecryptPassword(loanGetDataRequest.LOAN_ID);
                string typeid = generalUtility.DecryptPassword(loanGetDataRequest.TYPE_ID);
                string firmid = generalUtility.DecryptPassword(loanGetDataRequest.FIRM_ID);
                string product = generalUtility.DecryptPassword(loanGetDataRequest.Product_ID);
                string date = generalUtility.DecryptPassword(loanGetDataRequest.valueDt);
                int firmid1 = Convert.ToInt32(firmid);
                int product1 = Convert.ToInt32(product);
                string Uri = appConfiguration.BaseUrlGen + "v1/Collection1/getLoanDetail?FIRM_ID=" + firmid1 + "&PRODUCT_ID=" + product1 + "&LOAN_ID=" + loanid + "&TYPE_ID=" + typeid + "&valueDt=" + date;
                //LoanDetailsResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<LoanDetailsResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getLoanData")]
        public ActionResult<LoanSearchResponse> Get([FromQuery]string loanid, string firmid, string productid)
        {
            EncryptedResponse nwresponse = new EncryptedResponse();
            if (ModelState.IsValid)
            {
                string Loanid = generalUtility.DecryptPassword(loanid);
                string firmId = generalUtility.DecryptPassword(firmid);
                string product = generalUtility.DecryptPassword(productid);
                int firmId1 = Convert.ToInt32(firmId);
                int product1 = Convert.ToInt32(product);

                string Uri = appConfiguration.BaseUrlGen + "v1/Collection1/getLoanData?loanid=" + Loanid + "&firmid=" + firmId1 + "&productid=" + product1 + "";
                //LoanSearchResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<LoanSearchResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpGet("getInstDetails")]
        public ActionResult<InstallmentDtlResponse> Get([FromQuery]CustomerGetRequest customerGetRequest)
        {
            EncryptedResponse nwresponse = new EncryptedResponse();
            if (ModelState.IsValid)
            {
                string loginid = generalUtility.DecryptPassword(customerGetRequest.LOGIN_ID);

                string Uri = appConfiguration.BaseUrlGen + "v1/Collection1/getInstDetails?LOGIN_ID=" + loginid + "&PRODUCT_ID=" + "";
                //InstallmentDtlResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<InstallmentDtlResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getLoanSettleDtls")]
        public ActionResult<LoanDetailsResponse> GetData([FromQuery]LoanGetDataRequest loanGetDataRequest)
        {
            EncryptedResponse nwresponse = new EncryptedResponse();
            if (ModelState.IsValid)
            {
                string loanid = generalUtility.DecryptPassword(loanGetDataRequest.LOAN_ID);
                string typeid = generalUtility.DecryptPassword(loanGetDataRequest.TYPE_ID);
                string firmid = generalUtility.DecryptPassword(loanGetDataRequest.FIRM_ID);
                string product = generalUtility.DecryptPassword(loanGetDataRequest.Product_ID);
                string date = generalUtility.DecryptPassword(loanGetDataRequest.valueDt);
                int firmid1 = Convert.ToInt32(firmid);
                int product1 = Convert.ToInt32(product);
                string Uri = appConfiguration.BaseUrlGen + "v1/Collection1/getLoanSettleDtls?FIRM_ID=" + firmid1 + "&PRODUCT_ID=" + product1+ "&LOAN_ID=" + loanid + "&TYPE_ID=" + typeid + "&valueDt="+ date;
                //LoanDetailsResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<LoanDetailsResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("getForclosureDtls")]
        public ActionResult<LoanDetailsResponse> Getforclosuredtl([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/Collection1/getForclosureDtls";
                //LoanDetailsResponse response = generalUtility.InvokePostHttpClient<LoanDetailsResponse, LoanGetDataRequest1>(loanGetDataRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("getForclosureDtls1")]
        public ActionResult<LoanDetailsResponse> Getforclosuredtl1([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/Collection1/getForclosureDtls1";
                // LoanDetailsResponse response = generalUtility.InvokePostHttpClient<LoanDetailsResponse, LoanGetDataRequest1>(loanGetDataRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("AddForclosureDtls")]
        public ActionResult<InstCollectionResponse> Addforclosuredtl([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/Collection1/AddForclosureDtls";
                //InstCollectionResponse response = generalUtility.InvokePostHttpClient<InstCollectionResponse, FloreclousreRequest>(request, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("MgetLoanDetails")]
        public ActionResult<LoanDetailsResponse> GetDtl([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/Collection1/MgetLoanDetails";
                //LoanDetailsResponse response = generalUtility.InvokePostHttpClient<LoanDetailsResponse, LoanGetDataRequest1>(loanGetDataRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("MgetInstDetails")]
        public ActionResult<InstallmentDtlResponse> GetData([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/Collection1/MgetInstDetails";
                //InstallmentDtlResponse response = generalUtility.InvokePostHttpClient<InstallmentDtlResponse, CustomerGetRequest>(customerGetRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("MgetLoanSettleDtls")]
        public ActionResult<LoanDetailsResponse> GetDataDtl([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/Collection1/MgetLoanSettleDtls";
                //LoanDetailsResponse response = generalUtility.InvokePostHttpClient<LoanDetailsResponse, LoanGetDataRequest1>(loanGetDataRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("IsDealer")]
        public ActionResult<CheckDealerResponse> GetDataDetail([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/Collection1/IsDealer";
                //CheckDealerResponse response = generalUtility.InvokePostHttpClient<CheckDealerResponse, CheckDealerRequest>(request, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("BulkCollection")]
        public ActionResult<CollectionBulkResponse> InsertInstallment([FromBody]CollectionBulkRequest request)
        {
            if (ModelState.IsValid)
            {
                //string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/Collection1/BulkCollection";
                CollectionBulkResponse response = generalUtility.InvokePostHttpClient<CollectionBulkResponse, CollectionBulkRequest>(request, Uri);
                //EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("getInterestCertificate")]
        public ActionResult<LoanDetailsResponse> GetInterestCertificate([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/Collection1/getInterestCertificate";
                //LoanDetailsResponse response = generalUtility.InvokePostHttpClient<LoanDetailsResponse, LoanGetDataRequest1>(loanGetDataRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getLoanDetails")]
        public ActionResult<LoanDetailsResponse> getLoanDetails([FromQuery]LoanGetDataRequest loanGetDataRequest)
        {
            EncryptedResponse nwresponse = new EncryptedResponse();
            if (ModelState.IsValid)
            {
                string loanid = generalUtility.DecryptPassword(loanGetDataRequest.LOAN_ID);
                string typeid = generalUtility.DecryptPassword(loanGetDataRequest.TYPE_ID);
                string firmid = generalUtility.DecryptPassword(loanGetDataRequest.FIRM_ID);
                string product = generalUtility.DecryptPassword(loanGetDataRequest.Product_ID);
                string date = generalUtility.DecryptPassword(loanGetDataRequest.valueDt);
                int firmid1 = Convert.ToInt32(firmid);
                int product1 = Convert.ToInt32(product);
                string Uri = appConfiguration.BaseUrlGen + "v1/Collection1/getLoanDetails?FIRM_ID=" + firmid1 + "&Product_ID=" + product1 + "&LOAN_ID=" + loanid + "&TYPE_ID=" + typeid + "&valueDt=" + date + "";
                //LoanDetailsResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<LoanDetailsResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getLoanSettleWaiverBifurication")]
        public ActionResult<getLoanSettleWaiverBifuricationResponse> getLoanSettleWaiverBifurication([FromQuery]LoanGetDataRequest loanGetDataRequest)
        {
            EncryptedResponse nwresponse = new EncryptedResponse();
            if (ModelState.IsValid)
            {
                string loanid = generalUtility.DecryptPassword(loanGetDataRequest.LOAN_ID);
                string typeid = generalUtility.DecryptPassword(loanGetDataRequest.TYPE_ID);
                string firmid = generalUtility.DecryptPassword(loanGetDataRequest.FIRM_ID);
                string product = generalUtility.DecryptPassword(loanGetDataRequest.Product_ID);
                string date = generalUtility.DecryptPassword(loanGetDataRequest.valueDt);
                int firmid1 = Convert.ToInt32(firmid);
                int product1 = Convert.ToInt32(product);
                string Uri = appConfiguration.BaseUrlGen + "v1/Collection1/getLoanSettleWaiverBifurication?FIRM_ID=" + firmid1+ "&PRODUCT_ID=" + product1 + "&LOAN_ID=" + loanid + "&TYPE_ID=" + typeid +  "&valueDt=" + date + "";
                //getLoanSettleWaiverBifuricationResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<getLoanSettleWaiverBifuricationResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getLoanSettleWaiverBifurication1")]
        public ActionResult<getLoanSettleWaiverBifuricationResponse> getLoanSettleWaiverBifurication1([FromQuery]LoanGetDataRequest1 loanGetDataRequest)
        {
            if (ModelState.IsValid)
            {
                string loanid = generalUtility.DecryptPassword(loanGetDataRequest.LOAN_ID);
                string typeid = generalUtility.DecryptPassword(loanGetDataRequest.TYPE_ID);
                string firmid = generalUtility.DecryptPassword(loanGetDataRequest.FIRM_ID);
                string product = generalUtility.DecryptPassword(loanGetDataRequest.Product_ID);
                string date = generalUtility.DecryptPassword(loanGetDataRequest.valueDt);
                string forepercent = generalUtility.DecryptPassword(loanGetDataRequest.fore_percent);

                int firmid1 = Convert.ToInt32(firmid);
                int product1 = Convert.ToInt32(product);
                int fore_per = Convert.ToInt32(forepercent);
                string Uri = appConfiguration.BaseUrlGen + "v1/Collection1/getLoanSettleWaiverBifurication1?FIRM_ID=" + firmid + "&PRODUCT_ID=" + product + "&LOAN_ID=" + loanid + "&TYPE_ID=" + typeid + "&valueDt=" + date + "&fore_percent="+ fore_per + "";
                // getLoanSettleWaiverBifuricationResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<getLoanSettleWaiverBifuricationResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getLoanSettleAdditionalChargeDetails")]
        public ActionResult<getLoanSettleAdditionalChargeResponse> getLoanSettleAdditionalChargeDetails([FromQuery]SettlmentChargeRequest loanGetDataRequest)
        {
            EncryptedResponse nwresponse = new EncryptedResponse();
            if (ModelState.IsValid)
            {
                string loanid = generalUtility.DecryptPassword(loanGetDataRequest.LOAN_ID);
                string branchid = generalUtility.DecryptPassword(loanGetDataRequest.BranchID);
                string firmid = generalUtility.DecryptPassword(loanGetDataRequest.FIRM_ID);
                string product = generalUtility.DecryptPassword(loanGetDataRequest.Product_ID);
                string inputdata = generalUtility.DecryptPassword(loanGetDataRequest.InputData);
                int firmid1 = Convert.ToInt32(firmid);
                int product1 = Convert.ToInt32(product);
                string Uri = appConfiguration.BaseUrlGen + "v1/Collection1/getLoanSettleAdditionalChargeDetails?FIRM_ID=" + firmid1 + "&PRODUCT_ID=" + product1 + "&LOAN_ID=" + loanid + "&BranchID=" + branchid + "&InputData=" + inputdata;
                //getLoanSettleAdditionalChargeResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<getLoanSettleAdditionalChargeResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPost("AutoSMSBulckcollection")]
        public ActionResult<ReceivedCashPaymentResponse> SMSReceivedCashPayment([FromBody]EncryptedRequest Request)
        {
            if(ModelState.IsValid)
            {
                string str = Request.inputdata;
                string uri = appConfiguration.BaseUrlGen + "v1/Collection1/AutoSMSBulckcollection";
                // ReceivedCashPaymentResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<ReceivedCashPaymentResponse>(uri, null);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);

            }
        }
        [HttpPost("VwChequeInHand")]
        public ActionResult<EncryptedResponse> VwChequeInHand([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string uri = appConfiguration.BaseUrlGen + "v1/Collection1/VwChequeInHand";
                EncryptedResponse response = generalUtility.InvokePostHttp(str, uri);
                return Ok(response);


            }
            else
            {
                return BadRequest(ModelState);

            }

        }
        [HttpPost("PenalCharge")]
        public ActionResult<EncryptedResponse> PenalCharge([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string uri = appConfiguration.BaseUrlGen + "v1/Collection1/PenalCharge";
                EncryptedResponse response = generalUtility.InvokePostHttp(str, uri);
                return Ok(response);


            }
            else
            {
                return BadRequest(ModelState);

            }

        }
    }
}
