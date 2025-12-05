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
    [Route("api/v1/RefundCancel")]
    public class RefundCancelController : Controller
    {
        RefundCancelManager Manager = new RefundCancelManager();

        [HttpGet("GetLoansForRefundCancel")]
        public ActionResult<GetLoanDetailsForRefundCancelResponse> GetLoansForRefundCancel([FromQuery]GetLoanDetailsForRefundCancelRequest Request)
        {
            if (ModelState.IsValid)
            {
                return Ok(Manager.GetLoansForRefundCancel(Request));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("RefundCancelRequest")]
        public ActionResult<RefundCancelResponse> RefundCancelRequest([FromBody]RefundCancelRequest request)
        {
            if (ModelState.IsValid)
            {
                RefundCancelResponse Response = Manager.RefundCancelRequest(request);
                return Ok(Response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("GetLoansForRefundCancelApproval")]
        public ActionResult<GetLoansForRefundCancelApprovalResponse> GetLoansForRefundCancelApproval([FromQuery]GetLoansForRefundCancelApprovalRequest Request)
        {
            if (ModelState.IsValid)
            {
                return Ok(Manager.GetLoansForRefundCancelApproval(Request));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("RefundCancelApproval")]
        public ActionResult<RefundCancelResponse> RefundCancelApproval([FromBody]RefundCancelApprovalRequest request)
        {
            if (ModelState.IsValid)
            {
                RefundCancelResponse Response = Manager.RefundCancelApproval(request);
                return Ok(Response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}