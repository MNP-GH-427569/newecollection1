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
    [Route("api/v1/Approval")]
    public class ApprovalController : Controller
    {
        [HttpPost("GetApproval")]
        public ActionResult<ApprovalResponses> GetDetailsForApproval([FromBody]ApprovalRequests request)
        {
            if (ModelState.IsValid)
            {
                ApprovalManager approvalManager = new ApprovalManager();
                return Ok(approvalManager.GetDetailsForApproval(request));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}
