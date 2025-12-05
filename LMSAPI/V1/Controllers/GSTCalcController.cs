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
    [Route("api/v1/GSTCalculation")]
    public class GSTCalcController : Controller
    {
        [HttpPost("GSTCalculation")]
        public ActionResult<GSTCalcResponse> GSTCalculation([FromBody]GSTCalcRequest request)
        {
            if (ModelState.IsValid)
            {
                GSTCalcManager manager = new GSTCalcManager();

                return Ok(manager.GSTCalculation(request));

            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}
