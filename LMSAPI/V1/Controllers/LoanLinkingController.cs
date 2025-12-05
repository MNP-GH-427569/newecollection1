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
    [Route("api/v1/LoanLinking")]
    public class LoanLinkingController : Controller
    {
        LoanLinkingManager manager = new LoanLinkingManager();
        [HttpPost("Add")]
        public ActionResult<LoanLinkingResponse> Post([FromBody]LoanLinkingRequest request)
        {
            if (ModelState.IsValid)
            {
                return Ok(manager.Add(request));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("DeLink")]
        public ActionResult<LoanLinkingResponse> Add([FromBody]LoanDeLinkingRequest request)
        {
            if (ModelState.IsValid)
            {
                return Ok(manager.Delink(request));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("GetLinkedDetails")]
        public ActionResult<GetLinkedResponse> GetLinkedDetails([FromBody] GetLoanLinkingRequest GetLinkedRequest)
        {
            if (ModelState.IsValid)
            {
                return Ok(manager.GetDetails(GetLinkedRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }

        }
        [HttpPost("GetDeLinkedDetails")]
        public ActionResult<DelinkResponse> GetDeLinkedDetails([FromBody] GetLoanLinkingRequest DelinkRequest)
        {
            if (ModelState.IsValid)
            {
                return Ok(manager.GetDelinkils(DelinkRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }

        }
        [HttpPost("GetLinkedList")]
        public ActionResult<GetLoanLinkingResponse> GetDtl([FromBody]GetLoanLinkingRequest request)
        {
            if (ModelState.IsValid)
            {
                return Ok(manager.getLinked(request));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}
