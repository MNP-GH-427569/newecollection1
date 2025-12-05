using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using LMSAPI.V1.BLL;
using LMSAPI.V1.Models.Response;
using LMSAPI.V1.Models.Request;

namespace LMSAPI.V1.Controllers
{
    [Produces("application/json")]
    [Route("api/v1/DisbursementCancel")]
    public class DisbursementCancelController : Controller
    {
        [HttpPost("Cancel")]
        public ActionResult<DisbursementCancelResponse> DisbursementCancel([FromBody] DisbursementCancelRequest disbursement)
        {
            if (ModelState.IsValid)
            {
                DisbursementCancelManager DisbCancelManager = new DisbursementCancelManager();
                return Ok(DisbCancelManager.DisbursementCancel(disbursement));

            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("DisbursementCancelGetData")]
        public ActionResult<DisbursementCancelGetResponse> DisbursementCancelGetData([FromBody] DisbursementCancelGetRequest disbursementCancelGetRequest)
        {
            if (ModelState.IsValid)
            {
                DisbursementCancelManager DisbCancelManager = new DisbursementCancelManager();
                return Ok(DisbCancelManager.DisbursementCancelGetData(disbursementCancelGetRequest));

            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getLoanCancelRefundDetails")]
        public ActionResult<LoanCancellationRefundGetResponse> getLoanCancelRefundDetails([FromQuery]LoanCancellationRefundGetRequest loanGetDataRequest)
        {
            if (ModelState.IsValid)
            {
                DisbursementCancelManager DisbCancelManager = new DisbursementCancelManager();
                return Ok(DisbCancelManager.getLoanCancelRefundDetails(loanGetDataRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getLoanCancelRefundDetailsForApproval")]
        public ActionResult<LoanCancellationRefundGetResponse> getLoanCancelRefundDetailsForApproval([FromQuery]LoanCancellationRefundGetRequest loanGetDataRequest)
        {
            if (ModelState.IsValid)
            {
                DisbursementCancelManager DisbCancelManager = new DisbursementCancelManager();
                return Ok(DisbCancelManager.getLoanCancelRefundDetailsForApproval(loanGetDataRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPost("getLoanCancelRefundApprovalDtl")]
        public ActionResult<getLCRApprovalDtlResponse> getLoanCancelRefundApprovalDtl([FromBody]getLCRApprovalDtlRequest DataRequest)
        {
            if (ModelState.IsValid)
            {
                DisbursementCancelManager DCancelManager = new DisbursementCancelManager();
                return Ok(DCancelManager.getLoanCancelRefundApprovalDtl(DataRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

    }
}
