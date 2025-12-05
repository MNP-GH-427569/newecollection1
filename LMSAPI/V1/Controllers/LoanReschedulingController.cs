using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using LMSAPI.V1.BLL;
using LMSAPI.V1.Models.Response;
using LMSAPI.V1.Models.Properties;
using LMSAPI.V1.Models.Request;

namespace LMSAPI.V1.Controllers
{
    [Produces("application/json")]
    [Route("api/v1/LoanRescheduling")]
    public class LoanReschedulingController : ControllerBase
    {
        [HttpGet("getLoanData")]
        public ActionResult<ReschedulingResponse> getLoanData([FromQuery]LoanSearchRequest loanSearchRequest)
        {
            if (ModelState.IsValid)
            {
                ReschedulingManager rescheduleManager = new ReschedulingManager();
                return Ok(rescheduleManager.GetLoanData(loanSearchRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpGet("getRescheduledetails")]
        public ActionResult<ReschedulingResponse> getRescheduledetails([FromQuery]ReschedulingRequest reschedRequest)
        {
            if (ModelState.IsValid)
            {
                ReschedulingManager rescheduleManager = new ReschedulingManager();
                return Ok(rescheduleManager.getRescheduledetails(reschedRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getRestructuringSchedule")]
        public ActionResult<ReschedulingResponse> getRestructuringSchedule([FromQuery]ReschedulingRequest reschedRequest)
        {
            if (ModelState.IsValid)
            {
                ReschedulingManager rescheduleManager = new ReschedulingManager();
                return Ok(rescheduleManager.getRestructuringSchedule(reschedRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost]
        public ActionResult<ReschedulingResponse> Post([FromBody]ReschedulingInputRequest reschinputRequest)
        {
            if (ModelState.IsValid)
            {
                ReschedulingManager rescheduleManager = new ReschedulingManager();
                return Ok(rescheduleManager.AddRescheduling(reschinputRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getLoansForApproval")]
        public ActionResult<ReschedulingResponse> getLoansForApproval()
        {
            if (ModelState.IsValid)
            {
                ReschedulingManager rescheduleManager = new ReschedulingManager();
                return Ok(rescheduleManager.getLoansForApproval());
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getLoanDetailsForApproval")]
        public ActionResult<ReschedulingResponse> getLoanDetailsForApproval([FromQuery]ReschedulingGetRequest reschedRequest)
        {
            if (ModelState.IsValid)
            {
                ReschedulingManager rescheduleManager = new ReschedulingManager();
                return Ok(rescheduleManager.getLoanDetailsForApproval(reschedRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("ReschedulingLoadDetails")]
        public ActionResult<LoadReschedulingResponse> ReschedulingLoadDetails([FromBody]GeneralRequest reschedRequest)
        {
            if (ModelState.IsValid)
            {
                ReschedulingManager rescheduleManager = new ReschedulingManager();
                return Ok(rescheduleManager.ReschedulingLoadDetails(reschedRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getRescheduledetailsForEntry")]
        public ActionResult<getRescheduledetailsForEntryResponse> getRescheduledetailsForEntry([FromQuery]getRescheduledetailsForEntryRequest reschedRequest)
        {
            if (ModelState.IsValid)
            {
                ReschedulingManager rescheduleManager = new ReschedulingManager();
                return Ok(rescheduleManager.getRescheduledetailsForEntry(reschedRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getReschedulecancelForEntry")]
        public ActionResult<getReschedulecancelForEntryResponse> getReschedulecancelForEntry([FromQuery]getReschedulecancelForEntryRequest reschedRequest)
        {
            if (ModelState.IsValid)
            {
                ReschedulingManager rescheduleManager = new ReschedulingManager();
                return Ok(rescheduleManager.getReschedulecancelForEntry(reschedRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getReschedulecancelForApproval")]
        public ActionResult<getReschedulecancelForEntryResponse> getReschedulecancelForApproval([FromQuery]getReschedulecancelForEntryRequest reschedRequest)
        {
            if (ModelState.IsValid)
            {
                ReschedulingManager rescheduleManager = new ReschedulingManager();
                return Ok(rescheduleManager.getReschedulecancelForApproval(reschedRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        //[HttpPost("ReschedulecancelPost")]
        //public ActionResult<getReschedulecancelPostResponse> ReschedulecancelPost([FromBody]ReschedulecancelPostRequest reschinputRequest)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        ReschedulingManager rescheduleManager = new ReschedulingManager();
        //        return Ok(rescheduleManager.ReschedulecancelPost(reschinputRequest));
        //    }
        //    else
        //    {
        //        return BadRequest(ModelState);
        //    }
        //}




        [HttpPost("ReschedulingEmiLoadDetails")]
        public ActionResult<ReschedulingEmiLoadDtlResponse> ReschedulingEmiLoadDetails([FromBody] ReschedulingEmiLoadDtlRequest reschedRequest)
        {
            if (ModelState.IsValid)
            {
                ReschedulingManager rescheduleManager = new ReschedulingManager();
                return Ok(rescheduleManager.ReschedulingEmiLoadDetails(reschedRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("ReschedulingROILoadDetails")]
        public ActionResult<ReschedulingROILoadDtlResponse> ReschedulingROILoadDetails([FromBody] ReschedulingROILoadDtlRequest reschedRequest)
        {
            if (ModelState.IsValid)
            {
                ReschedulingManager rescheduleManager = new ReschedulingManager();
                return Ok(rescheduleManager.ReschedulingROILoadDetails(reschedRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getEmiReschedulecancelForEntry")]
        public ActionResult<getEmiReschedulecancelForEntryResponse> getEmiReschedulecancelForEntry([FromQuery] getEmiReschedulecancelForEntryRequest reschedRequest)
        {
            if (ModelState.IsValid)
            {
                ReschedulingManager rescheduleManager = new ReschedulingManager();
                return Ok(rescheduleManager.getEmiReschedulecancelForEntry(reschedRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getROIReschedulecancelForEntry")]
        public ActionResult<getROIReschedulecancelForEntryResponse> getROIReschedulecancelForEntry([FromQuery] getROIReschedulecancelForEntryRequest reschedRequest)
        {
            if (ModelState.IsValid)
            {
                ReschedulingManager rescheduleManager = new ReschedulingManager();
                return Ok(rescheduleManager.getROIReschedulecancelForEntry(reschedRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getEmiRescheduledetailsForEntry")]
        public ActionResult<getEmiRescheduledetailsForEntryResponse> getEmiRescheduledetailsForEntry([FromQuery] getEmiRescheduledetailsForEntryRequest reschedRequest)
        {
            if (ModelState.IsValid)
            {
                ReschedulingManager rescheduleManager = new ReschedulingManager();
                return Ok(rescheduleManager.getEmiRescheduledetailsForEntry(reschedRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getROIRescheduledetailsForEntry")]
        public ActionResult<getROIRescheduledetailsForEntryResponse> getROIRescheduledetailsForEntry([FromQuery] getROIRescheduledetailsForEntryRequest reschedRequest)
        {
            if (ModelState.IsValid)
            {
                ReschedulingManager rescheduleManager = new ReschedulingManager();
                return Ok(rescheduleManager.getROIRescheduledetailsForEntry(reschedRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("EmiLoanRescheduling")]
        public ActionResult<EmiReschedulingResponse> EmiloanRescheduling([FromBody] EmiReschedulingInputRequest reschinputRequest)
        {
            if (ModelState.IsValid)
            {
                ReschedulingManager rescheduleManager = new ReschedulingManager();
                return Ok(rescheduleManager.EmiloanRescheduling(reschinputRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("ROILoanRescheduling")]
        public ActionResult<ROIReschedulingResponse> RoiloanRescheduling([FromBody] ROIReschedulingInputRequest reschinputRequest)
        {
            if (ModelState.IsValid)
            {
                ReschedulingManager rescheduleManager = new ReschedulingManager();
                return Ok(rescheduleManager.RoiloanRescheduling(reschinputRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getEmiRescheduledetails")]
        public ActionResult<EmiReschedulingResponse> getEmiRescheduledetails([FromQuery] EmiReschedulingRequest reschedRequest)
        {
            if (ModelState.IsValid)
            {
                ReschedulingManager rescheduleManager = new ReschedulingManager();
                return Ok(rescheduleManager.getEmiRescheduledetails(reschedRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getROIRescheduledetails")]
        public ActionResult<ROIReschedulingResponse> getROIRescheduledetails([FromQuery] ROIReschedulingRequest reschedRequest)
        {
            if (ModelState.IsValid)
            {
                ReschedulingManager rescheduleManager = new ReschedulingManager();
                return Ok(rescheduleManager.getROIRescheduledetails(reschedRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

    }

}