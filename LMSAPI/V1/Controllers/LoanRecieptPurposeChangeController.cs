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
    public class LoanRecieptPurposeChangeController : ControllerBase
    {
        LoanRecieptPurposeChangeManager loanRecieptPurposeChangeManager = new LoanRecieptPurposeChangeManager();

        [HttpPost("LoanRecieptPurposeChange")]

        public ActionResult<LoanRecieptPurposeChangeResponse> LoanRecieptPurposeChange([FromBody]LoanRecieptPurposeChangeRequest request)
        {
            if (ModelState.IsValid)
            {
                LoanRecieptPurposeChangeResponse Response = loanRecieptPurposeChangeManager.LoanRecieptPurposeChange(request);
                return Ok(Response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }



        [HttpPost("PurposeUpdate")]

        public ActionResult<PurposeUpdateResponse> PurposeUpdate([FromBody]PurposeUpdateRequest request)
        {
            if (ModelState.IsValid)
            {
                PurposeUpdateResponse Response = loanRecieptPurposeChangeManager.PurposeUpdate(request);
                return Ok(Response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPost("LoanRecieptInsert")]

        public ActionResult<LoanRecieptInsertResponse> LoanRecieptInsert([FromBody]LoanRecieptInsertRequest request)
        {
            if (ModelState.IsValid)
            {
                LoanRecieptInsertResponse Response = loanRecieptPurposeChangeManager.LoanRecieptInsert(request);
                return Ok(Response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }


        [HttpPost("GetLoanReciept")]

        public ActionResult<GetLoanRecieptResponse> GetLoanReciept([FromBody]GetLoanRecieptRequest request)
        {
            if (ModelState.IsValid)
            {
                GetLoanRecieptResponse Response = loanRecieptPurposeChangeManager.GetLoanReciept(request);
                return Ok(Response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPost("LoanRecieptDashboard")]

        public ActionResult<LoanRecieptDashboardResponse> LoanRecieptDashboard([FromBody]LoanRecieptDashboardRequest request)
        {
            if (ModelState.IsValid)
            {
                //LoanRecieptDashboardResponse Response = loanRecieptPurposeChangeManager.LoanRecieptDashboard(request);
                return Ok(Response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }



        [HttpPost("LoanRecieptDropdown")]

        public ActionResult<LoanRecieptDropdownResponse> LoanRecieptDropdown([FromBody]LoanRecieptDropdownRequest request)
        {
            if (ModelState.IsValid)
            {

                LoanRecieptDropdownResponse Response = loanRecieptPurposeChangeManager.LoanRecieptDropdown(request);
                return Ok(Response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPost("Confirm")]

        public ActionResult<ConfirmResponse> Confirm([FromBody]ConfirmRequest request)
        {
            if (ModelState.IsValid)
            {

                ConfirmResponse Response = loanRecieptPurposeChangeManager.Confirm(request);
                return Ok(Response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }


    }
}