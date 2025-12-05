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
    [Route("api/v1/Reports")]
    public class ReportController : Controller
    {
        [HttpGet("getAccountStatement")]
        public ActionResult<AccountStatementResponse> Get([FromQuery]AccountStatementRequest accountStatementRequest)
        {
            if (ModelState.IsValid)
            {
                ReportManager reportManager = new ReportManager();
                return Ok(reportManager.GetAccountStatement(accountStatementRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getInstallmentSchedule")]
        public ActionResult<InstallmentScheduleResponse> Get([FromQuery]InstallmentScheduleRequest installmentScheduleRequest)
        {
            if (ModelState.IsValid)
            {
                ReportManager reportManager = new ReportManager();
                return Ok(reportManager.GetInstallmentSchedule(installmentScheduleRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getCustomerDetails")]
        public ActionResult<CustomerDetailsResponse> Get([FromQuery]CustomerDetailsRequest customerDetailsRequest)
        {
            if (ModelState.IsValid)
            {
                ReportManager reportManager = new ReportManager();
                return Ok(reportManager.GetCustomerDetails(customerDetailsRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getCollectionDetails")]
        public ActionResult<CollectionReportResponse> Get(int optionID, [FromQuery]CollectionReportRequest collectionReportRequest)
        {
            if (ModelState.IsValid)
            {
                ReportManager reportManager = new ReportManager();
                return Ok(reportManager.GetCollectionDetails(optionID, collectionReportRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getLoanDashboard")]
        public ActionResult<LoanDashboardResponse> Get([FromQuery]FirmRequest firmRequest)
        {
            if (ModelState.IsValid)
            {
                ReportManager reportManager = new ReportManager();
                return Ok(reportManager.GetLoanDatashboard(firmRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getDisbursementData")]
        public ActionResult<DisbursementDataResponse> Get([FromQuery]DisbursementDataRequest disbursementDataRequest)
        {
            if (ModelState.IsValid)
            {
                ReportManager reportManager = new ReportManager();
                return Ok(reportManager.GetDisbursementData(disbursementDataRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getSettlementData")]
        public ActionResult<DisbursementDataResponse> Get([FromQuery]DisbursementDataRequest disbursementDataRequest, int flag)
        {
            if (ModelState.IsValid)
            {
                ReportManager reportManager = new ReportManager();
                return Ok(reportManager.GetSettlementDetails(disbursementDataRequest, flag));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getTATReport")]
        public ActionResult<TATReportResponse> Get([FromQuery]TATDataRequest tATDataRequest, int flag)
        {
            if (ModelState.IsValid)
            {
                ReportManager reportManager = new ReportManager();
                return Ok(reportManager.GetTATReport(tATDataRequest, flag));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getAccountStatementDtl")]
        public ActionResult<AccountStatementDtlResponse> Get(string loanID)
        {
            if (ModelState.IsValid)
            {
                ReportManager reportManager = new ReportManager();
                return Ok(reportManager.GetAccountStatementDtlData(loanID));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpGet("getCustomerWiseBalanceReport")]
        public ActionResult<CustomerWiseDtlResponse> Get()
        {
            if (ModelState.IsValid)
            {
                ReportManager reportManager = new ReportManager();
                return Ok(reportManager.GetCustomerWiseBalanceData());
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getChargeDtlReport")]
        public ActionResult<CustomerWiseDtlResponse> GetCustomerChargedtl(string loanID)
        {
            if (ModelState.IsValid)
            {
                ReportManager reportManager = new ReportManager();
                return Ok(reportManager.GetCustomerChargedtl(loanID));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getOverDueExtract")]
        public ActionResult<OverdueExtractResponse> Get([FromQuery]OverDueExtractRequest overDueExtractRequest)
        {
            if (ModelState.IsValid)
            {
                ReportManager reportManager = new ReportManager();
                return Ok(reportManager.GetOverDueExtract(overDueExtractRequest));

            }
            else
            {
                return BadRequest(ModelState);

            }
        }
        [HttpGet("getLoanDetails")]
        public ActionResult<LoandetailsReportResponse> Get([FromQuery]LoandetailsReportRequest loandetailsRequest)
        {
            if (ModelState.IsValid)
            {
                ReportManager reportManager = new ReportManager();
                return Ok(reportManager.GetLoanDetails(loandetailsRequest));

            }
            else
            {
                return BadRequest(ModelState);

            }
        }
        [HttpGet("GetNPADetails")]
        public ActionResult<NPAReportResponse> Get([FromQuery]NPAReportRequest npadetailsRequest)
        {
            if (ModelState.IsValid)
            {
                ReportManager reportManager = new ReportManager();
                return Ok(reportManager.GetNPADetails(npadetailsRequest));

            }
            else
            {
                return BadRequest(ModelState);

            }
        }
        [HttpGet("GetDisbursementDetails")]
        public ActionResult<DisbursementReportResponse> Get([FromQuery]DisbursementReportRequest disbrptdetailsRequest)
        {
            if (ModelState.IsValid)
            {
                ReportManager reportManager = new ReportManager();
                return Ok(reportManager.GetDisbursementReportDetails(disbrptdetailsRequest));

            }
            else
            {
                return BadRequest(ModelState);

            }
        }


        [HttpGet("getSettlementDetails")]
        public ActionResult<SettlementDetailsResponse> Get([FromQuery]SettlmentReportRequest settlementRequest)
        {
            if (ModelState.IsValid)
            {
                ReportManager reportManager = new ReportManager();
                return Ok(reportManager.GetSettlementDetls(settlementRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpGet("getLoanOverDueDetails")]
        public ActionResult<OverdueReportResponse> Get([FromQuery]OverDueReportRequest overduerptRequest)
        {
            if (ModelState.IsValid)
            {
                ReportManager reportManager = new ReportManager();
                return Ok(reportManager.GetLoanOverDueDetails(overduerptRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getPortfolioExtract")]
        public ActionResult<PortfolioExtractResponse> Get([FromQuery]GeneralRequest generalRequest)
        {
            if (ModelState.IsValid)
            {
                ReportManager reportManager = new ReportManager();
                return Ok(reportManager.GetPortfolioExtract(generalRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getDealerLoanData")]
        public ActionResult<DealerLoanDataResponse> Get([FromQuery]DealerLoanDataRequest dealerLoanDataRequest)
        {
            if (ModelState.IsValid)
            {
                ReportManager reportManager = new ReportManager();
                return Ok(reportManager.GetDealerLoanData(dealerLoanDataRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getLatePayment")]
        public ActionResult<LatePaymentReportResponse> Get([FromQuery]LatePaymentReportRequest latePaymentRequest)
        {
            if (ModelState.IsValid)
            {
                ReportManager reportManager = new ReportManager();
                return Ok(reportManager.GetLatePayment(latePaymentRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getPDDReportDetails")]
        public ActionResult<DocumentResponse> Get([FromQuery]PDDDetailsRequest pdddtlRequest)
        {
            if (ModelState.IsValid)
            {
                ReportManager reportManager = new ReportManager();
                return Ok(reportManager.GetPDDocList(pdddtlRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpGet("getDisbursalPaymentDtl")]
        public ActionResult<DisbursalPaymentDtlResponse> Get([FromQuery]DisbursalPaymentDtlRequest disbursalPaymentRequest)
        {
            if (ModelState.IsValid)
            {
                ReportManager reportManager = new ReportManager();
                return Ok(reportManager.GetDisbursalPaymentDtl(disbursalPaymentRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpGet("getReportDetails")]
        public ActionResult<ReportDetailsResponse> GetReportDtl(int productID)
        {
            if (ModelState.IsValid)
            {
                ReportManager reportManager = new ReportManager();
                return Ok(reportManager.GetReportDetails(productID));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getCreditBuraueReport")]
        public ActionResult<CreditBuraueResponse> Get(int type)
        {
            if (ModelState.IsValid)
            {
                ReportManager reportManager = new ReportManager();
                return Ok(reportManager.GetCreditBuraueReport(type));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }


        [HttpGet("GetAccountNo")]
        public ActionResult<AccountResponse> GetAccountNo()
        {
            if (ModelState.IsValid)
            {
                ReportManager reportManager = new ReportManager();
                return Ok(reportManager.GetLoanAccountNo());
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("GetReportsUser")]
        public ActionResult<GetReportResponse> GetReportsUser([FromQuery]GetReportRequest Request)
        {
            if (ModelState.IsValid)
            {
                ReportManager reportManager = new ReportManager();
                GetReportResponse Response = reportManager.GetReportsUser(Request);
                return Ok(Response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}

