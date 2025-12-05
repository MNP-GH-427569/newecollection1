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
    [Route("api/v1/AccrualReport")]
    public class AccrualReportController : Controller
    {
        [HttpGet]
        public ActionResult<AccrualReportResponse> Get([FromQuery]AccrualReportRequest accrualReportRequest)
        {
            if (ModelState.IsValid)
            {
                AccrualReportManager accrualReportManager = new AccrualReportManager();
                return Ok(accrualReportManager.Get(accrualReportRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}
