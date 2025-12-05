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
    [Route("api/[controller]")]
    [ApiController]
    public class MonthlyPayoutController : ControllerBase
    {
        [HttpPost("MonthlyPayout")]
        public ActionResult<MonthlyPayoutResponse> Posst([FromBody]MonthlyPayoutRequest monthlypayoutRequest)
        {
            if (ModelState.IsValid)
            {
                MonthlyPayoutManager ecollectionManager = new MonthlyPayoutManager();

                return Ok(ecollectionManager.MonthlyPayout(monthlypayoutRequest));

            }
            else
            {
                return BadRequest(ModelState);
            }

        }
    }
}