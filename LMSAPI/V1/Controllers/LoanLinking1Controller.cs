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
    [Route("api/v1/LoanLinking1")]
    public class LoanLinking1Controller : Controller
    {
        LoanLinking1Manager manager = new LoanLinking1Manager();
        [HttpPost("Add1")]
        public ActionResult<LoanLinkingResponse> Post([FromBody]LoanLinkingRequest request)
        {
            if (ModelState.IsValid)
            {
                return Ok(manager.Add1(request));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("DeLink1")]
        public ActionResult<LoanLinkingResponse> Add([FromBody]LoanDeLinkingRequest request)
        {
            if (ModelState.IsValid)
            {
                return Ok(manager.Delink1(request));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("GetLinkedDetails1")]
        public ActionResult<GetLinkedResponse> GetLinkedDetails([FromBody] GetLoanLinkingRequest GetLinkedRequest)
        {
            if (ModelState.IsValid)
            {
                return Ok(manager.GetDetails1(GetLinkedRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }

        }
        [HttpPost("GetDeLinkedDetails1")]
        public ActionResult<DelinkResponse> GetDeLinkedDetails([FromBody] GetLoanLinkingRequest DelinkRequest)
        {
            if (ModelState.IsValid)
            {
                return Ok(manager.GetDelinkils1(DelinkRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }

        }
        [HttpPost("GetLinkedList1")]
        public ActionResult<GetLoanLinkingResponse> GetDtl([FromBody]GetLoanLinkingRequest request)
        {
            if (ModelState.IsValid)
            {
                return Ok(manager.getLinked1(request));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}
