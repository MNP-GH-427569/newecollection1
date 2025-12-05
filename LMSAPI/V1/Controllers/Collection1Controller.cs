using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using LMSAPI.V1.BLL;
using LMSAPI.V1.Models.Response;
using LMSAPI.V1.Models.Properties;
using LMSAPI.V1.Models.Request;

namespace LMSAPI.V1.Controllers
{
    [Produces("application/json")]
    [Route("api/v1/Collection1")]
    public class Collection1Controller : Controller
    {

        [HttpGet("getLoanDetails")]
        public ActionResult<LoanDetailsResponse> Get([FromQuery]LoanGetDataRequest loanGetDataRequest)
        {
            if (ModelState.IsValid)
            {
                CollectionManager1 collectionManager = new CollectionManager1();
                return Ok(collectionManager.GetLoanDetails(loanGetDataRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getLoanDetail")]
        public ActionResult<LoanDetailsResponse> Getdtl([FromQuery]LoanGetDataRequest loanGetDataRequest)
        {
            if (ModelState.IsValid)
            {
                CollectionManager1 collectionManager = new CollectionManager1();
                return Ok(collectionManager.GetLoanDetail(loanGetDataRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("MgetLoanDetails")]
        public ActionResult<LoanDetailsResponse> GetDtl([FromBody]LoanGetDataRequest loanGetDataRequest)
        {
            if (ModelState.IsValid)
            {
                CollectionManager1 collectionManager = new CollectionManager1();
                return Ok(collectionManager.MortgaeGetLoanDtls(loanGetDataRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPost]
        public ActionResult<InstCollectionResponse> Post([FromBody]CollectionRequest collectionRequest)
        {
            if (ModelState.IsValid)
            {
                CollectionManager1 collectionManager = new CollectionManager1();
                return Ok(collectionManager.AddInstCollection(collectionRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("SettlementPost")]
        public ActionResult<InstCollectionResponse> SettlementPost([FromBody]SettlementRequest settlementRequest)
        {
            if (ModelState.IsValid)
            {
                CollectionManager1 collectionManager = new CollectionManager1();
                return Ok(collectionManager.SettlementPost(settlementRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("SettlementSavePost")]
        public ActionResult<InstCollectionResponse> SettlementSavePost([FromBody]SettlementSaveRequest settlementRequest)
        {
            if (ModelState.IsValid)
            {
                CollectionManager1 collectionManager = new CollectionManager1();
                return Ok(collectionManager.SettlementSavePost(settlementRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("SettlementSavePost1")]
        public ActionResult<InstCollectionResponse1> SettlementSavePost1([FromBody]SettlementSaveRequest1 settlementRequest)
        {
            if (ModelState.IsValid)
            {
                CollectionManager1 collectionManager = new CollectionManager1();
                return Ok(collectionManager.SettlementSavePost1(settlementRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPost("GetSettlementDtlForApproval")]
        public ActionResult<CollectionGetApprovalResponse> GetSettlementDtlForApproval([FromBody]settlementApprovalgetRequest request)
        {
            if (ModelState.IsValid)
            {
                CollectionManager1 collectionManager = new CollectionManager1();
                return Ok(collectionManager.GetSettlementDtlForApproval(request));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("SettlementDtlApprovalPost")]
        public ActionResult<CollectionApprovalResponse> SettlementDtlApprovalPost([FromBody]settlementApprovalRequest request)
        {
            if (ModelState.IsValid)
            {
                CollectionManager1 collectionManager = new CollectionManager1();
                return Ok(collectionManager.SettlementDtlApprovalPost(request));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("SettlementDtlApprovalPost1")]
        public ActionResult<CollectionApprovalResponse> SettlementDtlApprovalPost1([FromBody]settlementApprovalRequest1 request)
        {
            if (ModelState.IsValid)
            {
                CollectionManager1 collectionManager = new CollectionManager1();
                return Ok(collectionManager.SettlementDtlApprovalPost1(request));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getLoanData")]
        public ActionResult<LoanSearchResponse> Get([FromQuery]string loanid, int firmid, int productid)
        {
            if (ModelState.IsValid)
            {
                CollectionManager1 collectionManager = new CollectionManager1();
                return Ok(collectionManager.GetLoanData(loanid, firmid, productid));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpGet("getInstDetails")]
        public ActionResult<InstallmentDtlResponse> Get([FromQuery]CustomerGetRequest customerGetRequest)
        {
            if (ModelState.IsValid)
            {
                CollectionManager1 collectionManager = new CollectionManager1();
                return Ok(collectionManager.GetCustomerDetails(customerGetRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("MgetInstDetails")]
        public ActionResult<InstallmentDtlResponse> GetData([FromBody]CustomerGetRequest customerGetRequest)
        {
            if (ModelState.IsValid)
            {
                CollectionManager1 collectionManager = new CollectionManager1();
                return Ok(collectionManager.MortgageGetCustomerDetails(customerGetRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getLoanSettleDtls")]
        public ActionResult<LoanDetailsResponse> GetData([FromQuery]LoanGetDataRequest loanGetDataRequest)
        {
            if (ModelState.IsValid)
            {
                CollectionManager1 collectionManager = new CollectionManager1();
                return Ok(collectionManager.GetLoanDtls(loanGetDataRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("getForclosureDtls")]
        public ActionResult<LoanDetailsResponse> Getforclosuredtl([FromBody]LoanGetDataRequest loanGetDataRequest)
        {
            if (ModelState.IsValid)
            {
                CollectionManager1 collectionManager = new CollectionManager1();
                return Ok(collectionManager.GetForclosureDtl(loanGetDataRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("getForclosureDtls1")]
        public ActionResult<LoanDetailsResponse> Getforclosuredtl1([FromBody]LoanGetDataRequest1 loanGetDataRequest)
        {
            if (ModelState.IsValid)
            {
                CollectionManager1 collectionManager = new CollectionManager1();
                return Ok(collectionManager.GetForclosureDtl1(loanGetDataRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("AddForclosureDtls")]
        public ActionResult<InstCollectionResponse> Addforclosuredtl([FromBody]FloreclousreRequest request)
        {
            if (ModelState.IsValid)
            {
                CollectionManager1 collectionManager = new CollectionManager1();
                return Ok(collectionManager.addForclosureDtl(request));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("MgetLoanSettleDtls")]
        public ActionResult<LoanDetailsResponse> GetDataDtl([FromBody]LoanGetDataRequest loanGetDataRequest)
        {
            if (ModelState.IsValid)
            {
                CollectionManager1 collectionManager = new CollectionManager1();
                return Ok(collectionManager.MortgageGetLoanDtls(loanGetDataRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("IsDealer")]
        public ActionResult<CheckDealerResponse> GetDataDetail([FromBody]CheckDealerRequest request)
        {
            if (ModelState.IsValid)
            {
                CollectionManager1 collectionManager = new CollectionManager1();
                return Ok(collectionManager.CheckDealerOrCustomer(request));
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
                CollectionManager1 collectionManager = new CollectionManager1();
                return Ok(collectionManager.BulkInstallment(request));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("getInterestCertificate")]
        public ActionResult<LoanDetailsResponse> GetInterestCertificate([FromBody]LoanGetDataRequest loanGetDataRequest)
        {
            if (ModelState.IsValid)
            {
                CollectionManager1 collectionManager = new CollectionManager1();
                return Ok(collectionManager.GetInterestDtl(loanGetDataRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpGet("getLoanSettleWaiverBifurication")]
        public ActionResult<getLoanSettleWaiverBifuricationResponse> getLoanSettleWaiverBifurication([FromQuery]LoanGetDataRequest loanGetDataRequest)
        {
            if (ModelState.IsValid)
            {
                CollectionManager1 collectionManager = new CollectionManager1();
                return Ok(collectionManager.getLoanSettleWaiverBifurication(loanGetDataRequest));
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
                CollectionManager1 collectionManager = new CollectionManager1();
                return Ok(collectionManager.getLoanSettleWaiverBifurication1(loanGetDataRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getLoanSettleAdditionalChargeDetails")]
        public ActionResult<getLoanSettleAdditionalChargeResponse> getLoanSettleAdditionalChargeDetails([FromQuery]SettlmentChargeRequest loanGetDataRequest)
        {
            if (ModelState.IsValid)
            {
                CollectionManager1 collectionManager = new CollectionManager1();
                return Ok(collectionManager.getLoanSettleAdditionalChargeDetails(loanGetDataRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPost("AutoSMSBulckcollection")]
        public ActionResult<ReceivedCashPaymentResponse>SMSReceivedCashPayment([FromBody]ReceivedCashPaymentRequest _ReceivedCashPaymentRequest)
        {
            if(ModelState.IsValid)
            {
                CollectionManager1 collectionManager = new CollectionManager1();
                return Ok(collectionManager.AutoSMSBulckcollection(_ReceivedCashPaymentRequest));


            }
            else
            {
                return BadRequest(ModelState);
                   
            }

        }

        [HttpPost("VwChequeInHand")]
        public ActionResult<VwChequeInHandResponse> VwChequeInHand([FromBody]VwChequeInHandRequest Request)
        {
            if (ModelState.IsValid)
            {
                CollectionManager1 collectionManager = new CollectionManager1();
                return Ok(collectionManager.VwChequeInHand(Request));


            }
            else
            {
                return BadRequest(ModelState);

            }

        }

        [HttpPost("PenalCharge")]
        public ActionResult<PenalChargeResponse> PenalCharge([FromBody]PenalChargeRequest Request)
        {
            if (ModelState.IsValid)
            {
                CollectionManager1 collectionManager = new CollectionManager1();
                return Ok(collectionManager.PenalCharge(Request));


            }
            else
            {
                return BadRequest(ModelState);

            }

        }

        [HttpPost("AddInstCollectionClosedAccess")]
        public ActionResult<InstCollectionResponse> AddInstCollectionClosedAccess([FromBody]CollectionRequest collectionRequest)
        {
            if (ModelState.IsValid)
            {
                CollectionManager1 collectionManager = new CollectionManager1();
                return Ok(collectionManager.AddInstCollectionClosedAccess(collectionRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }



    }
}
