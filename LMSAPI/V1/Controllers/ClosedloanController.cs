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
    [Route("api/v1/Closedloan")]
    public class ClosedloanController : Controller
    {
        [HttpPost("GetClosedloanDetail")]
        public ActionResult<ClosedloandetailResponse> GetClosedloanDetail([FromBody]ClosedloanGetdetailRequest closedloanGetdetailRequest)
        {
            if (ModelState.IsValid)
            {
                ClosedloanManager closedloanManager = new ClosedloanManager();
                return Ok(closedloanManager.GetClosedloanDetail(closedloanGetdetailRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("GetClosedloanDetails1")]
        public ActionResult<ClosedloandetailResponse> GetClosedloanDetails1([FromBody]ClosedloanGetdetailRequest closedloanGetdetailRequest)
        {
            if (ModelState.IsValid)
            {
                ClosedloanManager closedloanManager = new ClosedloanManager();
                return Ok(closedloanManager.GetClosedloanDetail1(closedloanGetdetailRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("ClosedloanCollection")]
        public ActionResult<InstCollectionResponse> PostClosedloanCollection([FromBody]CollectionRequest collectionRequest)
        {
            if (ModelState.IsValid)
            {
                ClosedloanManager closedloanManager = new ClosedloanManager();
                return Ok(closedloanManager.ClosedloanCollection(collectionRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("ClosedloanCollection1")]
        public ActionResult<InstCollectionResponse> PostClosedloanCollection1([FromBody]CollectionRequest collectionRequest)
        {
            if (ModelState.IsValid)
            {
                ClosedloanManager closedloanManager = new ClosedloanManager();
                return Ok(closedloanManager.ClosedloanCollection1(collectionRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("GetClosedLoanTerminationviewer")]
        public ActionResult<GetClosedLoanTerminationviewerResponse> GetClosedLoanTerminationviewer([FromBody]LoanClosureCancellationRequest loanClosureCancellationRequest)
        {
            if (ModelState.IsValid)
            {
                ClosedloanManager closedloanManager = new ClosedloanManager();
                return Ok(closedloanManager.GetClosedLoanTerminationviewer(loanClosureCancellationRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("JsuitCostConfirmation")]
        public ActionResult<JsuitCostConfirmationResponse> JsuitCostConfirmation([FromBody]JsuitCostConfirmationRequest Request)
        {
            if (ModelState.IsValid)
            {
                ClosedloanManager closedloanManager = new ClosedloanManager();
                return Ok(closedloanManager.JsuitCostConfirmation(Request));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}
