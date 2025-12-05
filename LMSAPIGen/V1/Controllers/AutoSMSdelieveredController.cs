using LMSAPIGen.V1.Utilities;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LMSAPIGen.V1.Models.Response;
using LMSAPIGen.V1.Models.Request;



namespace LMSAPIGen.V1.Controllers
{
    [TokenValidator]
    [Route("api/v1/AutoSMSdelievered ")]
    [ApiController]
    public class AutoSMSdelieveredController :Controller
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();

        [HttpPost("AutoSMSforDueEmi")]
        public ActionResult<AutoSMSdeliveredResponce> Post([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/AutoSMSdelievered /AutoSMSforDueEmi";
                //AutoSMSdeliveredResponce response = generalUtility.InvokePostHttpClient<AutoSMSdeliveredResponce, AutoSMSdeliveredRequest>(autoSMSdeliveredRequest, Uri);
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
