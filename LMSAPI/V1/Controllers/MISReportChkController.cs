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
    [Route("api/v1/MISReportsChk")]
    public class MISReportChkController : Controller
    {
        [HttpGet("getReportList")]
        public ActionResult<ReportDataResponse> Get()
        {
            if (ModelState.IsValid)
            {
                MISReportChkManager reportManager = new MISReportChkManager();
                return Ok(reportManager.getReportList());
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getReportFieldList")]
        public ActionResult<ReportDataResponse> Get(int reportID)
        {
            if (ModelState.IsValid)
            {
                MISReportChkManager reportManager = new MISReportChkManager();
                return Ok(reportManager.getReportFieldList(reportID));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getReportQuery")]
        public ActionResult<GenerateReportResponse> Get(string dataList, int reportID)
        {
            if (ModelState.IsValid)
            {
                MISReportChkManager reportManager = new MISReportChkManager();
                return Ok(reportManager.GetReportQuery(dataList, reportID));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

    }
}

