using LMSAPI.V1.BLL;
using LMSAPI.V1.Models.Response;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPI.V1.Controllers
{
    [Produces("application/json")]
    [Route("api/v1/FunctionFill")]
    public class FunctionFillController:Controller
    {
        FunctionFillManager adhocManager = new FunctionFillManager();
        [HttpGet("GetFunctionFill")]
        public ActionResult<FunctionFillResponse> Get()
        {
            if (ModelState.IsValid)
            {

                return Ok(adhocManager.GetFunctionDetails());
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}
