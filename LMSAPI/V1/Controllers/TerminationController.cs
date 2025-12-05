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
    [Route("api/v1/Termination")]
    public class TerminationController : Controller
    {
        TerminationManager manager = new TerminationManager();
        [HttpPost("GetData")]
        public ActionResult<TerminationResponse> getData([FromBody]TerminationRequest request)
        {
            if (ModelState.IsValid)
            {

                return Ok(manager.GetData(request));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("GetDataDtl")]
        public ActionResult<TerminationDtlResponse> getDataDtl([FromBody]TerminationRequest request)
        {
            if (ModelState.IsValid)
            {

                return Ok(manager.GetDataDtl(request));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}
