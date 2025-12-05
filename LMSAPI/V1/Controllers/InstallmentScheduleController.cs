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
    [Route("api/v1/InstallmentSchedule")]
    public class InstallmentScheduleController : Controller
    {
        [HttpGet]
        public ActionResult<InstScheduleResponse> Get([FromQuery]EMICalculatorRequest emiCalculatorRequest)
        {
            if (ModelState.IsValid)
            {
                InstScheduleManager instScheduleManager = new InstScheduleManager();
                return Ok(instScheduleManager.GetInstScheduleData(emiCalculatorRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}
