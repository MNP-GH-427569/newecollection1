using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LMSAPIGen.V1.Models.Request;
using LMSAPIGen.V1.Models.Response;
using LMSAPIGen.V1.Utilities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;


namespace LMSAPIGen.V1.Controllers
{
    [TokenValidator]
    [Produces("application/json")]
    [Route("api/v1/Holiday")]
    public class HolidayMasterController:Controller
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();
        EncryptedResponse nwresponse = new EncryptedResponse();
        [HttpGet("getHolidays")]
        public ActionResult<HolidayMasterResponse> Get(FirmRequest firmRequest)
        {
            if (ModelState.IsValid)
            {
                string firmid = generalUtility.DecryptPassword(firmRequest.FIRM_ID);
                int firmid1 = Convert.ToInt32(firmid);
                string Uri = appConfiguration.BaseUrlGen + "v1/Holiday/getHolidays?FIRM_ID=" + firmid1 + "";
                //HolidayMasterResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<HolidayMasterResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
      
        [HttpGet("getbranches")]
        public ActionResult<BranchMasterResponse> Get([FromQuery]FirmRequest firmRequest,string stateID)
        {
            if (ModelState.IsValid)
            {
                string firmid = generalUtility.DecryptPassword(firmRequest.FIRM_ID);
                string stateID1 = generalUtility.DecryptPassword(stateID);
                int firmid1 = Convert.ToInt32(firmid);
                int stateID2 = Convert.ToInt32(stateID1);
                string Uri = appConfiguration.BaseUrlGen + "v1/Holiday/getbranches?FIRM_ID=" + firmid1 + "&stateID="+ stateID2 + "";
                //BranchMasterResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<BranchMasterResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost]
        public ActionResult<HolidayMasterResponse> Post([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/Holiday";
                //HolidayMasterResponse response = generalUtility.InvokePostHttpClient<HolidayMasterResponse, HolidayMasterRequest>(holidayMasterRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("UpdateHoliday")]
        public ActionResult<HolidayMasterResponse> Put([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/Holiday/UpdateHoliday";
                //HolidayMasterResponse response = generalUtility.InvokePostHttpClient<HolidayMasterResponse, HolidayMasterRequest>(holidayMasterRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("DeleteHoliday")]
        public ActionResult<HolidayMasterResponse> Patch([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/Holiday/DeleteHoliday";
                //HolidayMasterResponse response = generalUtility.InvokePostHttpClient<HolidayMasterResponse, HolidayMasterRequest>(holidayMasterRequest, Uri);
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
