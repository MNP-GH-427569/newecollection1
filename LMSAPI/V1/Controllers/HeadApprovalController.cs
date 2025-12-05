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
    [Route("api/v1/[controller]")]
    [ApiController]
    public class HeadApprovalController : ControllerBase
    {
        HeadApprovalManager headapprovalManager = new HeadApprovalManager();

        [HttpPost("HeadApproval")]

        public ActionResult<HeadApprovalResponse> HeadApproval([FromBody]HeadApprovalRequest request)
        {
            if (ModelState.IsValid)
            {
                HeadApprovalResponse Response = headapprovalManager.HeadApproval(request);
                return Ok(Response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

    }
}