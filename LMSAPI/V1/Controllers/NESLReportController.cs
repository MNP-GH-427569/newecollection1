using LMSAPI.V1.BLL;
using LMSAPI.V1.Models.Request;
using LMSAPI.V1.Models.Response;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPI.V1.Controllers
{
    [Produces("application/json")]
    [Route("api/v1/NESL")]
    public class NESLReportController : Controller
    {
        [HttpPost("NESLReport")]
        public ActionResult<NESLReportResponse> NESLReport([FromBody]NESLReportRequest neslreportrequest)
        {
            if (ModelState.IsValid)
            {
                NESLReportManager neslreportmanager = new NESLReportManager();
                return Ok(neslreportmanager.NESLReport(neslreportrequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}
