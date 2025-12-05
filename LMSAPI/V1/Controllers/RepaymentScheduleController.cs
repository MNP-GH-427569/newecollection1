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
    [Route("api/v1/RepaymentSchedule")]
    public class RepaymentScheduleController : Controller
    {
        [HttpGet]
        public ActionResult<RepaymentScheduleResponse> Get([FromQuery]RepaymentScheduleRequest repaymentScheduleRequest)
        {
            if (ModelState.IsValid)
            {
                RepaymentScheduleManager repaymentScheduleManager = new RepaymentScheduleManager();
                return Ok(repaymentScheduleManager.GetRepaymentScheduleData(repaymentScheduleRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}
