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
    [Route("api/v1/CAMReport")]

    public class CAMReportController : Controller
    {
        //[HttpPost("LoanTrackDetails")]
        //public ActionResult<CAMReportResponse> PostLoanTrackDtls([FromBody]LoanTrackDtlRequest lntrackRequest)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        CAMReportManager CAMRptManager = new CAMReportManager();
        //        return Ok(CAMRptManager.AddLoanTrackDtls(lntrackRequest));
        //    }
        //    else
        //    {
        //        return BadRequest(ModelState);
        //    }
        //}
        //[HttpPost("NetWorthDetails")]
        //public ActionResult<CAMReportResponse> PostNetWorthDtls([FromBody]NetWorthDtlRequest networthRequest)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        CAMReportManager CAMRptManager = new CAMReportManager();
        //        return Ok(CAMRptManager.AddNetWorthDtls(networthRequest));
        //    }
        //    else
        //    {
        //        return BadRequest(ModelState);
        //    }
        //}
        //[HttpPost("ITRDetails")]
        //public ActionResult<CAMReportResponse> PostITRDtls([FromBody]ITRDtlRequest itrRequest)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        CAMReportManager CAMRptManager = new CAMReportManager();
        //        return Ok(CAMRptManager.AddITRDtls(itrRequest));
        //    }
        //    else
        //    {
        //        return BadRequest(ModelState);
        //    }
        //}
        //[HttpPost("LegalDetails")]
        //public ActionResult<CAMReportResponse> PostLegalDtls([FromBody]LegalDtlRequest legalRequest)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        CAMReportManager CAMRptManager = new CAMReportManager();
        //        return Ok(CAMRptManager.AddLegalDtls(legalRequest));
        //    }
        //    else
        //    {
        //        return BadRequest(ModelState);
        //    }
        //}
        //[HttpPost("CollSecurityDetails")]
        //public ActionResult<CAMReportResponse> PostCollSecurityDtls([FromBody]CollSecDtlRequest collsecRequest)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        CAMReportManager CAMRptManager = new CAMReportManager();
        //        return Ok(CAMRptManager.AddCollSecurityDtls(collsecRequest));
        //    }
        //    else
        //    {
        //        return BadRequest(ModelState);
        //    }
        //}
        //[HttpPost("BusinessProfileDetails")]
        //public ActionResult<CAMReportResponse> PostBusiProfileDtls([FromBody]BusiProfileDtlRequest busprofRequest)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        CAMReportManager CAMRptManager = new CAMReportManager();
        //        return Ok(CAMRptManager.AddBusiProfileDtls(busprofRequest));
        //    }
        //    else
        //    {
        //        return BadRequest(ModelState);
        //    }
        //}
        //[HttpPost("FinancialDetails")]
        //public ActionResult<CAMReportResponse> PostFinancialDtls([FromBody]FinancialDtlRequest findtlRequest)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        CAMReportManager CAMRptManager = new CAMReportManager();
        //        return Ok(CAMRptManager.AddFinancialDtls(findtlRequest));
        //    }
        //    else
        //    {
        //        return BadRequest(ModelState);
        //    }
        //}
        //[HttpPost("CustomerProfile")]
        //public ActionResult<CAMReportResponse> PostCustomerProfile([FromBody]CustomerProfileDtlRequest custprofdtlRequest)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        CAMReportManager CAMRptManager = new CAMReportManager();
        //        return Ok(CAMRptManager.AddCustProfileDtls(custprofdtlRequest));
        //    }
        //    else
        //    {
        //        return BadRequest(ModelState);
        //    }
        //}
        //[HttpGet("GetCollSecDetails")]
        //public ActionResult<CollateralSecResponse> Get([FromQuery]CollateralSecurity collateralSecurity)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        CAMReportManager rptManager = new CAMReportManager();
        //        return Ok(rptManager.GetCollateral(collateralSecurity));
        //    }
        //    else
        //    {
        //        return BadRequest(ModelState);
        //    }
        //}

        //[HttpGet("GetLoanTrackDetails")]
        //public ActionResult<LoanTrackDtlResponse> GetLoanTrack([FromQuery]LoanTrackDetail loanTrackDetail)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        CAMReportManager rptManager = new CAMReportManager();
        //        return Ok(rptManager.GetLoanTrackDtls(loanTrackDetail));
        //    }
        //    else
        //    {
        //        return BadRequest(ModelState);
        //    }
        //}
        //[HttpGet("GetNetWorthDetails")]
        //public ActionResult<NetWorthDtlResponse> GetNetWorth([FromQuery]LoanTrackDetail loanTrackDetail)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        CAMReportManager rptManager = new CAMReportManager();
        //        return Ok(rptManager.GetNetWorthDtls(loanTrackDetail));
        //    }
        //    else
        //    {
        //        return BadRequest(ModelState);
        //    }
        //}
        //[HttpGet("GetITRDetails")]
        //public ActionResult<ITRDtlsResponse> GetITR([FromQuery]LoanTrackDetail loanTrackDetail)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        CAMReportManager rptManager = new CAMReportManager();
        //        return Ok(rptManager.GetITRDtls(loanTrackDetail));
        //    }
        //    else
        //    {
        //        return BadRequest(ModelState);
        //    }
        //}
        //[HttpGet("GetLegalDetails")]
        //public ActionResult<LegalDtlResponse> GetLegal([FromQuery]LoanTrackDetail loanTrackDetail)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        CAMReportManager rptManager = new CAMReportManager();
        //        return Ok(rptManager.GetLegalDtls(loanTrackDetail));
        //    }
        //    else
        //    {
        //        return BadRequest(ModelState);
        //    }
        //}
        //[HttpGet("GetBusiProfileDetails")]
        //public ActionResult<BusiProfileResponse> GetBusiProfileDtls([FromQuery]LoanTrackDetail loanTrackDetail)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        CAMReportManager rptManager = new CAMReportManager();
        //        return Ok(rptManager.GetBusiProfileDtls(loanTrackDetail));
        //    }
        //    else
        //    {
        //        return BadRequest(ModelState);
        //    }
        //}
        //[HttpGet("GetFinancialDetails")]
        //public ActionResult<FinancialDataResponse> GetFinancial([FromQuery]LoanTrackDetail loanTrackDetail)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        CAMReportManager rptManager = new CAMReportManager();
        //        return Ok(rptManager.GetFinancialDtls(loanTrackDetail));
        //    }
        //    else
        //    {
        //        return BadRequest(ModelState);
        //    }
        //}
        //[HttpGet("GetCAMReportDtls")]
        //public ActionResult<CAMReportResponse> Get([FromQuery]CAMReportRequest camdtlRequest)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        CAMReportManager rptManager = new CAMReportManager();
        //        return Ok(rptManager.GetCAMReportDtls(camdtlRequest));
        //    }
        //    else
        //    {
        //        return BadRequest(ModelState);
        //    }
        //}
        //[HttpPost("GetCAMReportDtls")] // temp customer
        //public ActionResult<CAMReportResponse> GetData([FromBody]CAMReportRequest camdtlRequest)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        CAMReportManager rptManager = new CAMReportManager();
        //        return Ok(rptManager.GetCAMReportDetails(camdtlRequest));
        //    }
        //    else
        //    {
        //        return BadRequest(ModelState);
        //    }
        //}

        //[HttpPost("GetCustomerAccountDtls")]
        //public ActionResult<CustomerAccountResponse> GetData([FromBody]CustomerAccountRequest ObjRequest)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        CAMReportManager rptManager = new CAMReportManager();
        //        return Ok(rptManager.GetCustomerAccountDtls(ObjRequest));
        //    }
        //    else
        //    {
        //        return BadRequest(ModelState);
        //    }
        //}
    }
}