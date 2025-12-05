using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using LMSAPIGen.V1.Models.Request;
using LMSAPIGen.V1.Models.Response;
using LMSAPIGen.V1.Utilities;
using System;

namespace LMSAPIGen.V1.Controllers
{
    [TokenValidator]
    [Produces("application/json")]
    [Route("api/v1/Reports")]
    public class ReportController : Controller
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();
        EncryptedResponse nwresponse = new EncryptedResponse();
        [HttpGet("getAccountStatement")]
        public ActionResult<AccountStatementResponse> Get([FromQuery]AccountStatementRequest accountStatementRequest)
        {
            if (ModelState.IsValid)
            {
                string firmid = generalUtility.DecryptPassword(accountStatementRequest.FIRM_ID);
                string loanno = generalUtility.DecryptPassword(accountStatementRequest.LOAN_NO);
                string accountno = generalUtility.DecryptPassword(accountStatementRequest.ACCOUNT_NO);
                string fromdt = generalUtility.DecryptPassword(accountStatementRequest.FROM_DT);
                string todt = generalUtility.DecryptPassword(accountStatementRequest.TO_DT);
                int firmid1 = Convert.ToInt32(firmid);
                int accountno1 = Convert.ToInt32(accountno);
                string Uri = appConfiguration.BaseUrlGen + "v1/Reports/getAccountStatement?FIRM_ID=" + firmid1 + "&LOAN_NO=" + loanno + "&ACCOUNT_NO=" + accountno1 + "&FROM_DT=" + fromdt + "&TO_DT=" + todt + "";
                //AccountStatementResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<AccountStatementResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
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
                string firmid = generalUtility.DecryptPassword(installmentScheduleRequest.FIRM_ID);
                string loanno = generalUtility.DecryptPassword(installmentScheduleRequest.LOAN_NO);
                int firmid1 = Convert.ToInt32(firmid);
                string Uri = appConfiguration.BaseUrlGen + "v1/Reports/getInstallmentSchedule?FIRM_ID=" + firmid1 + "&LOAN_NO=" + loanno + "";
                //InstallmentScheduleResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<InstallmentScheduleResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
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
                string firmid = generalUtility.DecryptPassword(customerDetailsRequest.FIRM_ID);
                string loanno = generalUtility.DecryptPassword(customerDetailsRequest.LOAN_NO);
                int firmid1 = Convert.ToInt32(firmid);
                string Uri = appConfiguration.BaseUrlGen + "v1/Reports/getCustomerDetails?FIRM_ID=" + firmid1 + "&LOAN_NO=" + loanno + "";
                //CustomerDetailsResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<CustomerDetailsResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getCollectionDetails")]
        public ActionResult<CollectionReportResponse> Get(string optionID, [FromQuery]CollectionReportRequest collectionReportRequest)
        {
            if (ModelState.IsValid)
            {
                string optionID1 = generalUtility.DecryptPassword(optionID);
                string firmid = generalUtility.DecryptPassword(collectionReportRequest.FIRM_ID);
                string loanno = generalUtility.DecryptPassword(collectionReportRequest.LOAN_NO);
                string fromdt = generalUtility.DecryptPassword(collectionReportRequest.FROM_DT);
                string todt = generalUtility.DecryptPassword(collectionReportRequest.TO_DT);
                int optionID2 = Convert.ToInt32(optionID1);
                int firmid1 = Convert.ToInt32(firmid);
                DateTime fromdt1 = Convert.ToDateTime(fromdt);
                DateTime todt1 = Convert.ToDateTime(todt);
                string Uri = appConfiguration.BaseUrlGen + "v1/Reports/getCollectionDetails?optionID=" + optionID2 + "&FIRM_ID=" + firmid1 + "&LOAN_NO=" + loanno + "&FROM_DT=" + fromdt1 + "&TO_DT=" + todt1 + "";
                //CollectionReportResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<CollectionReportResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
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
                string firmid = generalUtility.DecryptPassword(firmRequest.FIRM_ID);
                string productid = generalUtility.DecryptPassword(firmRequest.ProductID);
                int firmid1 = Convert.ToInt32(firmid);
                int productid1 = Convert.ToInt32(productid);
                string Uri = appConfiguration.BaseUrlGen + "v1/Reports/getLoanDashboard?FIRM_ID=" + firmid1 + "&ProductID="+ productid1 + "";
                //LoanDashboardResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<LoanDashboardResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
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
                string branchid = generalUtility.DecryptPassword(disbursementDataRequest.BRANCH_ID);
                string fromdt = generalUtility.DecryptPassword(disbursementDataRequest.FROM_DATE);
                string todt = generalUtility.DecryptPassword(disbursementDataRequest.TO_DATE);
                int branchid1 = Convert.ToInt32(branchid);
                DateTime fromdt1 = Convert.ToDateTime(fromdt);
                DateTime todt1 = Convert.ToDateTime(todt);
                string Uri = appConfiguration.BaseUrlGen + "v1/Reports/getDisbursementData?BRANCH_ID=" + branchid1 + "&FROM_DATE=" + fromdt1 + "&TO_DATE=" + todt1 + "";
                //DisbursementDataResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<DisbursementDataResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getSettlementData")]
        public ActionResult<DisbursementDataResponse> Get([FromQuery]DisbursementDataRequest disbursementDataRequest, string flag)
        {
            if (ModelState.IsValid)
            {
                string branchid = generalUtility.DecryptPassword(disbursementDataRequest.BRANCH_ID);
                string fromdt = generalUtility.DecryptPassword(disbursementDataRequest.FROM_DATE);
                string todt = generalUtility.DecryptPassword(disbursementDataRequest.TO_DATE);
                int branchid1 = Convert.ToInt32(branchid);
                DateTime fromdt1 = Convert.ToDateTime(fromdt);
                DateTime todt1 = Convert.ToDateTime(todt);
                string Uri = appConfiguration.BaseUrlGen + "v1/Reports/getSettlementData?BRANCH_ID=" + branchid1 + "&FROM_DATE=" + fromdt1 + "&TO_DATE=" + todt1 + "";
                //DisbursementDataResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<DisbursementDataResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getTATReport")]
        public ActionResult<TATReportResponse> Get([FromQuery]TATDataRequest tATDataRequest, string flag)
        {
            if (ModelState.IsValid)
            {
                string firmid = generalUtility.DecryptPassword(tATDataRequest.FIRM_ID);
                string productid = generalUtility.DecryptPassword(tATDataRequest.PRODUCT_ID);
                string applid = generalUtility.DecryptPassword(tATDataRequest.APPLICATION_ID);
                string empcode = generalUtility.DecryptPassword(tATDataRequest.EMP_CODE);
                string flag1 = generalUtility.DecryptPassword(flag);
                int firmid1 = Convert.ToInt32(firmid);
                int productid1 = Convert.ToInt32(productid);
                int applid1 = Convert.ToInt32(applid);
                int flag2 = Convert.ToInt32(flag1);
                string Uri = appConfiguration.BaseUrlGen + "v1/Reports/getTATReport?FIRM_ID=" + firmid1 + "&PRODUCT_ID=" + productid1 + "&APPLICATION_ID=" + applid1 + "&EMP_CODE=" + empcode + "&flag=" + flag2 + "";
                //TATReportResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<TATReportResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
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
                string loanID1 = generalUtility.DecryptPassword(loanID);
                string Uri = appConfiguration.BaseUrlGen + "v1/Reports/getAccountStatementDtl?loanID=" + loanID1 + "";
                //AccountStatementDtlResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<AccountStatementDtlResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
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
                string Uri = appConfiguration.BaseUrlGen + "v1/Reports/getCustomerWiseBalanceReport";
                //CustomerWiseDtlResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<CustomerWiseDtlResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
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
                string loanID1 = generalUtility.DecryptPassword(loanID);
                string Uri = appConfiguration.BaseUrlGen + "v1/Reports/getChargeDtlReport?loanID=" + loanID1 + "";
                //CustomerWiseDtlResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<CustomerWiseDtlResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getOverdueExtract")]
        public ActionResult<OverdueExtractResponse> Get([FromQuery]OverDueExtractRequest overDueExtractRequest)
        {
            if (ModelState.IsValid)

            {
                string firmid = generalUtility.DecryptPassword(overDueExtractRequest.FIRM_ID);
                string productid = generalUtility.DecryptPassword(overDueExtractRequest.PRODUCT_ID);
                string asondt = generalUtility.DecryptPassword(overDueExtractRequest.AsOn_DT);
                int firmid1 = Convert.ToInt32(firmid);
                int productid1 = Convert.ToInt32(productid);
                DateTime asondt1 = Convert.ToDateTime(asondt);
                string Uri = appConfiguration.BaseUrlGen + "v1/Reports/getOverDueExtract?FIRM_ID=" + firmid1 + "&PRODUCT_ID=" + productid1 + "&AsOn_DT=" + asondt1 + "";
                //OverdueExtractResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<OverdueExtractResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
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
                string firmid = generalUtility.DecryptPassword(loandetailsRequest.FIRM_ID);
                string productid = generalUtility.DecryptPassword(loandetailsRequest.Product_ID);
                string fromdt = generalUtility.DecryptPassword(loandetailsRequest.FROM_DT);
                string todt = generalUtility.DecryptPassword(loandetailsRequest.TO_DT);
                int firmid1 = Convert.ToInt32(firmid);
                int productid1 = Convert.ToInt32(productid);
                DateTime fromdt1 = Convert.ToDateTime(fromdt);
                DateTime todt1 = Convert.ToDateTime(todt);
                string Uri = appConfiguration.BaseUrlGen + "v1/Reports/getLoanDetails?FIRM_ID=" + firmid1 + "&PRODUCT_ID=" + productid1 + "&FROM_DT=" + fromdt1 + "&TO_DT=" + todt1 + "";
                //LoandetailsReportResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<LoandetailsReportResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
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
                string firmid = generalUtility.DecryptPassword(npadetailsRequest.FIRM_ID);
                string productid = generalUtility.DecryptPassword(npadetailsRequest.Product_ID);
                int firmid1 = Convert.ToInt32(firmid);
                int productid1 = Convert.ToInt32(productid);
                string Uri = appConfiguration.BaseUrlGen + "v1/Reports/GetNPADetails?FIRM_ID=" + firmid1 + "&PRODUCT_ID=" + productid1 + "";
                //NPAReportResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<NPAReportResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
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
                string firmid = generalUtility.DecryptPassword(disbrptdetailsRequest.FIRM_ID);
                string productid = generalUtility.DecryptPassword(disbrptdetailsRequest.Product_ID);
                int firmid1 = Convert.ToInt32(firmid);
                int productid1 = Convert.ToInt32(productid);
                string Uri = appConfiguration.BaseUrlGen + "v1/Reports/GetDisbursementDetails?FIRM_ID=" + firmid1 + "&PRODUCT_ID=" + productid1 + "";
                //DisbursementReportResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<DisbursementReportResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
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
                string loanid = generalUtility.DecryptPassword(settlementRequest.loan_ID);
                string SettlementDate1 = generalUtility.DecryptPassword(settlementRequest.SettlementDate);
                //int loanid1 = Convert.ToInt32(loanid);
                DateTime SettlementDate2 = Convert.ToDateTime(SettlementDate1);
                string Uri = appConfiguration.BaseUrlGen + "v1/Reports/getSettlementDetails?loan_ID=" + loanid + "&SettlementDate=" + SettlementDate2 + "";
                //SettlementDetailsResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<SettlementDetailsResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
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
                string firmid = generalUtility.DecryptPassword(generalRequest.FIRM_ID);
                string productid = generalUtility.DecryptPassword(generalRequest.PRODUCT_ID);
                int firmid1 = Convert.ToInt32(firmid);
                int productid1 = Convert.ToInt32(productid);
                string Uri = appConfiguration.BaseUrlGen + "v1/Reports/getPortfolioExtract?FIRM_ID=" + firmid1 + "&PRODUCT_ID=" + productid1 + "";
                //PortfolioExtractResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<PortfolioExtractResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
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
                string dealerid = generalUtility.DecryptPassword(dealerLoanDataRequest.dealer_id);
                string checkbox1 = generalUtility.DecryptPassword(dealerLoanDataRequest.checkbox);
                string loanfromdt = generalUtility.DecryptPassword(dealerLoanDataRequest.Loan_FROM_DT);
                string loantodt = generalUtility.DecryptPassword(dealerLoanDataRequest.Loan_TO_DT);
                string paidfromdt = generalUtility.DecryptPassword(dealerLoanDataRequest.Paid_FROM_DT);
                string paidtodate = generalUtility.DecryptPassword(dealerLoanDataRequest.Paid_TO_DT);
                string branchid = generalUtility.DecryptPassword(dealerLoanDataRequest.branch_id);
                int branchid1 = Convert.ToInt32(branchid);
                string Uri = appConfiguration.BaseUrlGen + "v1/Reports/getDealerLoanData?dealer_id=" + dealerid + "&checkbox="+ checkbox1 + "&Loan_FROM_DT=" + loanfromdt + "&Loan_TO_DT=" + loantodt + "&Paid_FROM_DT=" + paidfromdt + "&Paid_TO_DT=" + paidtodate + "&branch_id=" + branchid1 + "";
                //DealerLoanDataResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<DealerLoanDataResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getLatePaymentDetails")]
        public ActionResult<LatePaymentReportResponse> Get([FromQuery]LatePaymentReportRequest latePaymentRequest)
        {
            if (ModelState.IsValid)
            {
                string loanid = generalUtility.DecryptPassword(latePaymentRequest.loan_ID);
                string fromdt = generalUtility.DecryptPassword(latePaymentRequest.FROM_DT);
                string todt = generalUtility.DecryptPassword(latePaymentRequest.TO_DT);
               // int loanid1 = Convert.ToInt32(loanid);
                DateTime fromdt1 = Convert.ToDateTime(fromdt);
                DateTime todt1 = Convert.ToDateTime(todt);
                string Uri = appConfiguration.BaseUrlGen + "v1/Reports/getLatePaymentDetails?loan_ID=" + loanid + "&FROM_DT=" + fromdt1 + "&TO_DT=" + todt1 + "";
                //LatePaymentReportResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<LatePaymentReportResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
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
                string firmid = generalUtility.DecryptPassword(overduerptRequest.FIRM_ID);
                string productid = generalUtility.DecryptPassword(overduerptRequest.PRODUCT_ID);
                int firmid1 = Convert.ToInt32(firmid);
                int productid1 = Convert.ToInt32(productid);
                string Uri = appConfiguration.BaseUrlGen + "v1/Reports/getLoanOverDueDetails?FIRM_ID=" + firmid1 + "&PRODUCT_ID=" + productid1 + "";
                //OverdueReportResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<OverdueReportResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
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
                string loanid = generalUtility.DecryptPassword(disbursalPaymentRequest.loan_id);
                string checkbox1 = generalUtility.DecryptPassword(disbursalPaymentRequest.checkbox);
                string disfromdt = generalUtility.DecryptPassword(disbursalPaymentRequest.Disbursal_FROM_DT);
                string distodt = generalUtility.DecryptPassword(disbursalPaymentRequest.Disbursal_TO_DT);
                string branchid = generalUtility.DecryptPassword(disbursalPaymentRequest.branch_id);
                int branchid1 = Convert.ToInt32(branchid);
                string Uri = appConfiguration.BaseUrlGen + "v1/Reports/getDisbursalPaymentDtl?loan_id=" + loanid + "&checkbox=" + checkbox1 + "&Disbursal_FROM_DT=" + disfromdt + "&Disbursal_TO_DT=" + distodt + "&branch_id=" + branchid1 + "";
                //DisbursalPaymentDtlResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<DisbursalPaymentDtlResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpGet("getReportDetails")]
        public ActionResult<ReportDetailsResponse> GetReportDtl(string productID)
        {
            if (ModelState.IsValid)
            {
                string productid = generalUtility.DecryptPassword(productID);
                int productid1 = Convert.ToInt32(productid);
                string Uri = appConfiguration.BaseUrlGen + "v1/Reports/getReportDetails?productID="+ productid1 + "";
                //ReportDetailsResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<ReportDetailsResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getCreditBuraueReport")]
        public ActionResult<CreditBuraueResponse> Get1(string type)
        {
            if (ModelState.IsValid)
            {
                string type1 = generalUtility.DecryptPassword(type);
                int type2 = Convert.ToInt32(type1);
                string Uri = appConfiguration.BaseUrlGen + "v1/Reports/getCreditBuraueReport?type=" + type2 + "";
                //CreditBuraueResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<CreditBuraueResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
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
                string firmid1 = generalUtility.DecryptPassword(Request.FirmID);
                string userid1 = generalUtility.DecryptPassword(Request.UserID);
                string productid1 = generalUtility.DecryptPassword(Request.ProductID);
                int firmid2 = Convert.ToInt32(firmid1);
                int userid2 = Convert.ToInt32(userid1);
                int productid2 = Convert.ToInt32(productid1);
                string Uri = appConfiguration.BaseUrlGen + "v1/Reports/GetReportsUser?FirmID=" + firmid2 + "&UserID=" + userid2 + "&ProductID=" + productid2 + "";
                //GetReportResponse rptDetails = generalUtility.InvokeGetHttpClientWithoutRequest<GetReportResponse>(Uri, null);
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

