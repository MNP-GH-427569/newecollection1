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
    [Route("api/v1/EMICalculator")]
    public class EMICalculatorController : Controller
    {
        [HttpGet]
        public ActionResult<EMICalculatorResponse> Get([FromQuery]EMICalculatorRequest emiCalculatorRequest)
        {
            if (ModelState.IsValid)
            {
                EMICalculatorManager emiCalculatorManager = new EMICalculatorManager();
                return Ok(emiCalculatorManager.Get(emiCalculatorRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpGet("EMI")]
        public ActionResult<EMICalculatorResponse> Getemi([FromQuery]EMICalculatorRequest emiCalculatorRequest)
        {
            if (ModelState.IsValid)
            {
                EMICalculatorManager emiCalculatorManager = new EMICalculatorManager();
                return Ok(emiCalculatorManager.GetEMI(emiCalculatorRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPost("GetIRR")]
        public ActionResult<IrrResponse> GetIRR([FromBody]IrrRequest Request)
        {
            if (ModelState.IsValid)
            {
                EMICalculatorManager emiCalculatorManager = new EMICalculatorManager();
                return Ok(emiCalculatorManager.GetIRR(Request));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}
