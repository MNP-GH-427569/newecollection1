using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LMSAPI.V1.BLL;
using LMSAPI.V1.Models.Request;
using LMSAPI.V1.Models.Response;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LMSAPI.V1.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class CibilSmsController : ControllerBase
    {
        CibilSmsManager cibilSmsManager = new CibilSmsManager();

        [HttpPost("CibilSms")]

        public ActionResult<CibilSmsResponse> CibilSms([FromBody]CibilSmsRequest request)
        {
            if (ModelState.IsValid)
            {
                CibilSmsResponse Response = cibilSmsManager.CibilSms(request);
                return Ok(Response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }


        [HttpPost("LoanCount")]

        public ActionResult<LoanCountResponse> LoanCount([FromBody]LoanCountRequest request)
        {
            if (ModelState.IsValid)
            {
                LoanCountResponse Response = cibilSmsManager.LoanCount(request);
                return Ok(Response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPost("Search")]

        public ActionResult<SearchResponse> Search([FromBody]SearchRequest request)
        {
            if (ModelState.IsValid)
            {
                SearchResponse Response = cibilSmsManager.Search(request);
                return Ok(Response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }


        [HttpPost("Dashboard")]

        public ActionResult<DashboardResponse> Dashboard([FromBody]DashboardRequest request)
        {
            if (ModelState.IsValid)
            {
                DashboardResponse Response = cibilSmsManager.Dashboard(request);
                return Ok(Response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }


        [HttpPost("DashboardReport")]

        public ActionResult<DashboardReportssResponse> DashboardReport([FromBody]DashboardReportRequest request)
        {
            if (ModelState.IsValid)
            {
                DashboardReportssResponse Response = cibilSmsManager.DashboardReport(request);
                return Ok(Response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }




        [HttpPost("Report")]

        public ActionResult<ReportssResponse> Report([FromBody]ReportRequest request)
        {
            if (ModelState.IsValid)
            {
                ReportssResponse Response = cibilSmsManager.Report(request);
                return Ok(Response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPost("Insert")]

        public ActionResult<InsertResponse> Insert([FromBody]InsertRequest request)
        {
            if (ModelState.IsValid)
            {
                InsertResponse Response = cibilSmsManager.Insert(request);
                return Ok(Response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

    }
}