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
    [Route("api/v1/IRRCalculator")]
    public class IRRCalculatorController : Controller
    {
        [HttpGet]
        public ActionResult<IRRCalculatorResponse> Get([FromQuery]IRRCalculatorRequest iRRCalculatorRequest)
        {
            if (ModelState.IsValid)
            {
                IRRCalculatorManager iRRCalculatorManager = new IRRCalculatorManager();
                return Ok(iRRCalculatorManager.Get(iRRCalculatorRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}
