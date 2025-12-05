using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using LMSAPIGen.V1.Models.Request;
using LMSAPIGen.V1.Utilities;
using LMSAPIGen.V1.Models.Response;


namespace LMSAPIGen.V1.Controllers
{
    [TokenValidator]
    [Produces("application/json")]
    [Route("api/v1/AllocationPriority")]
    public class AllocationPriorityController : Controller
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();
        [HttpGet("getAllocationPriorityData")]
        public ActionResult<AllocationPriorityResponse> Get([FromQuery]FirmRequest firmRequest)
        {
            EncryptedResponse nwresponse = new EncryptedResponse();
            if (ModelState.IsValid)
            {
                string firmid = generalUtility.DecryptPassword(firmRequest.FIRM_ID);
                string Uri = appConfiguration.BaseUrlGen + "v1/AllocationPriority/getAllocationPriorityData?FIRM_ID=" + Convert.ToInt32(firmid) + "";
                //AllocationPriorityResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<AllocationPriorityResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getLoanChargeData")]
        public ActionResult<AllocationPriorityResponse> Get([FromQuery]GeneralRequest generalRequest)
        {
            EncryptedResponse nwresponse = new EncryptedResponse();
            if (ModelState.IsValid)
            {
                string firmid = generalUtility.DecryptPassword(generalRequest.FIRM_ID);
                string productid = generalUtility.DecryptPassword(generalRequest.PRODUCT_ID);
                string Uri = appConfiguration.BaseUrlGen + "v1/AllocationPriority/getLoanChargeData?FIRM_ID=" + Convert.ToInt32(firmid) + "&PRODUCT_ID=" + Convert.ToInt32(productid) + "";
                //AllocationPriorityResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<AllocationPriorityResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getAllocationPriorityChgDetails")]
        public ActionResult<AllocationPriorityChgResponse> Get([FromQuery]FirmRequest firmRequest, string allocationPriorityID)
        {
            EncryptedResponse nwresponse = new EncryptedResponse();
            if (ModelState.IsValid)
            {
                string firmid = generalUtility.DecryptPassword(firmRequest.FIRM_ID);
                string allocationPrioId = generalUtility.DecryptPassword(allocationPriorityID);
                string Uri = appConfiguration.BaseUrlGen + "v1/AllocationPriority/getAllocationPriorityChgDetails?FIRM_ID=" + Convert.ToInt32(firmid) + "&allocationPriorityID=" + Convert.ToInt32(allocationPrioId) + "";
                //AllocationPriorityChgResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<AllocationPriorityChgResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost]
        public ActionResult<AllocationPriorityResponse> Post([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/AllocationPriority";
                //AllocationPriorityResponse response = generalUtility.InvokePostHttpClient<AllocationPriorityResponse, AllocationPriorityRequest>(allocationPriorityRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("UpdateAllocationPriority")]
        public ActionResult<AllocationPriorityResponse> Put([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/AllocationPriority/UpdateAllocationPriority";
                //AllocationPriorityResponse response = generalUtility.InvokePostHttpClient<AllocationPriorityResponse, AllocationPriorityRequest>(allocationPriorityRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("DeleteAllocationPriority")]
        public ActionResult<AllocationPriorityResponse> Patch([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/AllocationPriority/DeleteAllocationPriority";
                //AllocationPriorityResponse response = generalUtility.InvokePostHttpClient<AllocationPriorityResponse, AllocationPriorityRequest>(allocationPriorityRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}


