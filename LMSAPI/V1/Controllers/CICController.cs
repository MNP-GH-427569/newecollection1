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
    [Route("api/v1/CIC")]
    public class CICController : Controller
    {
        [HttpPost("CICReport")]
        public ActionResult<CICResponse> CICReport([FromBody]CICRequest cicrequest)
        {
            if (ModelState.IsValid)
            {
                CICManager cicmanager = new CICManager();
                return Ok(cicmanager.CICReport(cicrequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}
