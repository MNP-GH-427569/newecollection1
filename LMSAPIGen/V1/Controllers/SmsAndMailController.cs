using LMSAPIGen.V1.Models.Request;
using LMSAPIGen.V1.Models.Response;
using LMSAPIGen.V1.Utilities;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPIGen.V1.Controllers
{   [TokenValidator]
    [Produces("application/json")]
    [Route("api/v1/SmsAndMailController")]
    public class SmsAndMailController : ControllerBase
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();
        EncryptedResponse nwresponse = new EncryptedResponse();
        [HttpPost("SendSMSAndMail")]
        public ActionResult<EncryptedResponse> SendSMSAndMail([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/SmsAndMailController/SendSMSAndMail";
                //StateMasterResponse response = generalUtility.InvokePostHttpClient<StateMasterResponse, StateMasterRequest>(stateMasterRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpGet("AutoSendSMSAndMail")]
        public ActionResult<EncryptedResponse> AutoSendSMSAndMail()
        {
            if (ModelState.IsValid)
            {
                string str = null;
                string Uri = appConfiguration.BaseUrlGen + "v1/SmsAndMailController/AutoSendSMSAndMail";
                //StateMasterResponse response = generalUtility.InvokePostHttpClient<StateMasterResponse, StateMasterRequest>(stateMasterRequest, Uri);
                EncryptedResponse response =generalUtility.EncryptedDtl(Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
        
    
}
