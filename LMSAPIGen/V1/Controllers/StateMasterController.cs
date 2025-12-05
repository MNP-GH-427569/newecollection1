using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using LMSAPIGen.V1.Models.Response;
using LMSAPIGen.V1.Models.Properties;
using LMSAPIGen.V1.Models.Request;
using LMSAPIGen.V1.Utilities;
using System;

namespace LMSAPIGen.V1.Controllers
{
    [TokenValidator]
    [Route("api/v1/States")]
    [ApiController]
    public class StateMasterController:Controller
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();
        EncryptedResponse nwresponse = new EncryptedResponse();
        [HttpGet("getStates")]
        public ActionResult<StateMasterResponse> Get(string flag,string countryID)
        {
            if (ModelState.IsValid)
            {

                string flag1 = generalUtility.DecryptPassword(flag);
                string countryID1 = generalUtility.DecryptPassword(countryID);


                string Uri = appConfiguration.BaseUrlGen + "v1/States/getStates?flag=" + Convert.ToInt32(flag1) + "&countryID=" + Convert.ToInt32(countryID1) + "";
                //StateMasterResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<StateMasterResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }      
        [HttpPost]
        public ActionResult<StateMasterResponse> Post([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/States";
                //StateMasterResponse response = generalUtility.InvokePostHttpClient<StateMasterResponse, StateMasterRequest>(stateMasterRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("UpdateStates")]
        public ActionResult<StateMasterResponse> Put([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/States/UpdateStates";
                //StateMasterResponse response = generalUtility.InvokePostHttpClient<StateMasterResponse, StateMasterRequest>(stateMasterRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("DeleteStates")]
        public ActionResult<StateMasterResponse> Patch([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/States/DeleteStates";
                //StateMasterResponse response = generalUtility.InvokePostHttpClient<StateMasterResponse, StateMasterRequest>(stateMasterRequest, Uri);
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
