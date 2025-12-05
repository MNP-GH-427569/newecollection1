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
    [Route("api/v1/LoanClosureCancellation")]
    public class LoanClosureCancellationController : ControllerBase
    {
        [HttpGet("getLoanDataaftersettlement")]
        public ActionResult<LoanClosureCancellationResponse> getLoanDataaftersettlement([FromQuery]LoanSearchRequest loanSearchRequest)
        {
            if (ModelState.IsValid)
            {
                LoanClosureCancellationManager LoanClosureCancellationManager = new LoanClosureCancellationManager();
                return Ok(LoanClosureCancellationManager.GetLoanData(loanSearchRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getLoanDataaftersettlement1")]
        public ActionResult<LoanClosureCancellationResponse> getLoanDataaftersettlement1([FromQuery]LoanSearchRequest loanSearchRequest)
        {
            if (ModelState.IsValid)
            {
                LoanClosureCancellationManager LoanClosureCancellationManager = new LoanClosureCancellationManager();
                return Ok(LoanClosureCancellationManager.GetLoanData1(loanSearchRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getLoanClosureCancellationData")]
        public ActionResult<getLoanClosureCancellationDataResponse> getLoanClosureCancellationData([FromQuery]LoanClosureCancellationRequest request)
        {
            if (ModelState.IsValid)
            {
                LoanClosureCancellationManager LoanClosureCancellationManager = new LoanClosureCancellationManager();
                return Ok(LoanClosureCancellationManager.getLoanClosureCancellationData(request));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("PostLoanClosureCancellation")]
        public ActionResult<PostLoanClosureCancellationDataResponse> PostLoanClosureCancellation([FromBody]PostLoanCancellationRequest request)
        {
            if (ModelState.IsValid)
            {
                LoanClosureCancellationManager LoanClosureCancellationManager = new LoanClosureCancellationManager();

                return Ok(LoanClosureCancellationManager.PostLoanClosureCancellation(request));

            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getLoanClosureCancellationDataforApproval")]
        public ActionResult<getLoanClosureCancellationDataApprovalResponse> getLoanClosureCancellationDataforApproval([FromQuery]LoanClosureCancellationRequest request)
        {
            if (ModelState.IsValid)
            {
                LoanClosureCancellationManager LoanClosureCancellationManager = new LoanClosureCancellationManager();
                return Ok(LoanClosureCancellationManager.getLoanClosureCancellationDataforApproval(request));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getLoanClosureCancellationTerminationviewer")]
        public ActionResult<getLoanClosureCancellationTerminationviewerResponse> getLoanClosureCancellationTerminationviewer([FromQuery]LoanClosureCancellationRequest request)
        {
            if (ModelState.IsValid)
            {
                LoanClosureCancellationManager LoanClosureCancellationManager = new LoanClosureCancellationManager();
                return Ok(LoanClosureCancellationManager.getLoanClosureCancellationTerminationviewer(request));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getLoanClosureCancellationTerminationviewer1")]
        public ActionResult<getLoanClosureCancellationTerminationviewerResponse1> getLoanClosureCancellationTerminationviewer1([FromQuery]LoanClosureCancellationRequest request)
        {
            if (ModelState.IsValid)
            {
                LoanClosureCancellationManager LoanClosureCancellationManager = new LoanClosureCancellationManager();
                return Ok(LoanClosureCancellationManager.getLoanClosureCancellationTerminationviewer1(request));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

    }
}
