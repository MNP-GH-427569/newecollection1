using LMSAPI.V1.Models.Response;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LMSAPI.V1.BLL;
using LMSAPI.V1.Models.Properties;
using LMSAPI.V1.Models.Request;

namespace LMSAPI.V1.Controllers
{
    [Produces("application/json")]
    [Route("api/v1/LoanClosure")]
    public class LoanClosureController : Controller
    {
        [HttpPost("LoanClosureRequestPost")]
        public ActionResult<LoanClosureResponse> LoanClosureRequestPost([FromBody]LoanClosureRequest request)
        {
            if (ModelState.IsValid)
            {
                LoanClosureManager manager = new LoanClosureManager();

                return Ok(manager.LoanClosureRequestPost(request));

            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("getClosureData")]
        public ActionResult<LoanClosureGetResponse> Get([FromBody]LoanClosureGetRequest loanDataRequest)
        {
            if (ModelState.IsValid)
            {
                LoanClosureManager manager = new LoanClosureManager();
                return Ok(manager.LoanClosureRequestGet(loanDataRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("LoanClosureApprovalPost")]
        public ActionResult<LoanClosureApprovalResponse> LoanClosureApprovalPost([FromBody]LoanClosureApprovalRequest request)
        {
            if (ModelState.IsValid)
            {
                LoanClosureManager manager = new LoanClosureManager();

                return Ok(manager.LoanClosureApprovalRequest(request));

            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("getLoanClosureApprovalGet")]
        public ActionResult<LoanClosureApprovalGetResponse> getLoanClosureApprovalGet([FromBody]LoanClosureApprovalGetRequest collRequestDataRequest)
        {
            if (ModelState.IsValid)
            {
                LoanClosureManager manager = new LoanClosureManager();
                return Ok(manager.GetLoanClosureApprovalGet(collRequestDataRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}
