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
    [Route("api/v1/AllocationPriority")]
    public class AllocationPriorityController : Controller
    {

        [HttpGet("getAllocationPriorityData")]
        public ActionResult<AllocationPriorityResponse> Get([FromQuery]FirmRequest firmRequest)
        {
            if (ModelState.IsValid)
            {
                AllocationPriorityManager allocationPriorityManager = new AllocationPriorityManager();
                return Ok(allocationPriorityManager.GetAllocationPriorityData(firmRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getLoanChargeData")]
        public ActionResult<AllocationPriorityResponse> Get([FromQuery]GeneralRequest generalRequest)
        {
            if (ModelState.IsValid)
            {
                AllocationPriorityManager allocationPriorityManager = new AllocationPriorityManager();
                return Ok(allocationPriorityManager.GetLoanChargeData(generalRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getAllocationPriorityChgDetails")]
        public ActionResult<AllocationPriorityChgResponse> Get([FromQuery]FirmRequest firmRequest, int allocationPriorityID)
        {
            if (ModelState.IsValid)
            {
                AllocationPriorityManager allocationPriorityManager = new AllocationPriorityManager();
                return Ok(allocationPriorityManager.GetAllocationPriorityChgDtl(firmRequest, allocationPriorityID));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost]
        public ActionResult<AllocationPriorityResponse> Post([FromBody]AllocationPriorityRequest allocationPriorityRequest)
        {
            if (ModelState.IsValid)
            {
                AllocationPriorityManager allocationPriorityManager = new AllocationPriorityManager();
                return Ok(allocationPriorityManager.AddAllocationPriority(allocationPriorityRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("UpdateAllocationPriority")]
        public ActionResult<AllocationPriorityResponse> Put([FromBody]AllocationPriorityRequest allocationPriorityRequest)
        {
            if (ModelState.IsValid)
            {
                AllocationPriorityManager allocationPriorityManager = new AllocationPriorityManager();
                return Ok(allocationPriorityManager.UpdateAllocationPriority(allocationPriorityRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("DeleteAllocationPriority")]
        public ActionResult<AllocationPriorityResponse> Patch([FromBody]AllocationPriorityRequest allocationPriorityRequest)
        {
            if (ModelState.IsValid)
            {
                AllocationPriorityManager allocationPriorityManager = new AllocationPriorityManager();
                return Ok(allocationPriorityManager.DeleteAllocationPriority(allocationPriorityRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}


