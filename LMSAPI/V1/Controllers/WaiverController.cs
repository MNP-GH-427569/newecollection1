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
    [Route("api/v1/[controller]")]
    [ApiController]
    public class WaiverController : ControllerBase
    {
        [HttpGet("GetBranch")]
        public ActionResult<WaiverResponse> GetBranchListForWaiverApproval([FromQuery]WaiverBranchRequest waivebrRequest)
        {
            if (ModelState.IsValid)
            {
                WaiverManager waiveManager = new WaiverManager();
                return Ok(waiveManager.GetWaiverBranchList(waivebrRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("GetCustomer")]
        public ActionResult<WaiverResponse> GetCustomersForWaiverApproval([FromQuery]WaiverCustRequest waivecRequest)
        {
            if (ModelState.IsValid)
            {
                WaiverManager waiveManager = new WaiverManager();
                return Ok(waiveManager.GetCustomersForWaiverApproval(waivecRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("GetWaiverDetailsForEntry")]
        public ActionResult<WaiverEntryResponse> GetWaiverDetailsForEntry([FromQuery]WaiverEntryRequest waiveRequest)
        {
            if (ModelState.IsValid)
            {
                WaiverManager waiveManager = new WaiverManager();
                return Ok(waiveManager.GetWaiverDetailsForEntry(waiveRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("GetWaiverDetails")]
        public ActionResult<WaiverResponse> GetWaiverDetailsForApproval([FromQuery]WaiverRequest waiveRequest)
        {
            if (ModelState.IsValid)
            {
                WaiverManager waiveManager = new WaiverManager();
                return Ok(waiveManager.GetWaiverDetailsForApproval(waiveRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPost("WaiverApproval")]
        public ActionResult<WaiverResponse> Post([FromBody]WaiverPaymentRequest waiveRequest)
        {
            if (ModelState.IsValid)
            {
                WaiverManager waiveManager = new WaiverManager();

                return Ok(waiveManager.AddWaiverPayment(waiveRequest));

            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("GetWaiverChargeAmt")]
        public ActionResult<WaiverChargeResponse> GetWaiverChargeAmt([FromQuery]WaiverChargeRequest waivechargeRequest)
        {
            if (ModelState.IsValid)
            {
                WaiverManager waiveManager = new WaiverManager();
                return Ok(waiveManager.GetWaiverChargeAmt(waivechargeRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPost("PostWaiverDetails")]
        public ActionResult<WaiverPostResponse> PostWaiverDetails([FromBody]waiverpostRequest waiveRequest)
        {
            if (ModelState.IsValid)
            {
                WaiverManager waiveManager = new WaiverManager();
                return Ok(waiveManager.PostWaiverDetails(waiveRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpGet("GetCommonReason")]
        public ActionResult<ReasonResponse> GetCommonReason([FromQuery]CommonReasonRequest request)
        {
            if (ModelState.IsValid)
            {
                WaiverManager waiveManager = new WaiverManager();
                return Ok(waiveManager.GetCommonReason(request));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}