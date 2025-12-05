using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using LMSAPIGen.V1.Models.Request;
using LMSAPIGen.V1.Models.Response;
using LMSAPIGen.V1.Utilities;
using System;

namespace LMSAPIGen.V1.Controllers
{
    [TokenValidator]
    [Produces("application/json")]
    [Route("api/v1/Purpose")]
    public class PurposeMasterController : Controller
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();
        [HttpPost("getPurpose")]
        public ActionResult<PurposeMasterResponse> Get([FromBody]EncryptedRequest Request, string flag)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string flag1 = generalUtility.DecryptPassword(flag);
                int flag2 = Convert.ToInt32(flag1);
                string Uri = appConfiguration.BaseUrlGen + "v1/Purpose/getPurpose?flag=" + flag2 + "";
                //PurposeMasterResponse response = generalUtility.InvokePostHttpClient<PurposeMasterResponse, FirmRequest1>(firmRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("getPurposeProductDtls")]
        public ActionResult<PurposeMasterResponse> Get(string purposeID,[FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string purposeID1 = generalUtility.DecryptPassword(purposeID);
                int purposeID2 = Convert.ToInt32(purposeID1);
                string Uri = appConfiguration.BaseUrlGen + "v1/Purpose/getPurposeProductDtls?purposeID="+ purposeID2 + "";
                //PurposeMasterResponse response = generalUtility.InvokePostHttpClient<PurposeMasterResponse, FirmRequest1>(firmRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }        
        [HttpPost("AddPurpose")]
        public ActionResult<PurposeMasterResponse> Post([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/Purpose/AddPurpose";
                //PurposeMasterResponse response = generalUtility.InvokePostHttpClient<PurposeMasterResponse, PurposeMasterRequest>(purposeMasterRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("UpdatePurpose")]
        public ActionResult<PurposeMasterResponse> Put([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/Purpose/UpdatePurpose";
                //PurposeMasterResponse response = generalUtility.InvokePostHttpClient<PurposeMasterResponse, PurposeMasterRequest>(purposeMasterRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("DeletePurpose")]
        public ActionResult<PurposeMasterResponse> Patch([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/Purpose/DeletePurpose";
                //PurposeMasterResponse response = generalUtility.InvokePostHttpClient<PurposeMasterResponse, PurposeMasterRequest>(purposeMasterRequest, Uri);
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
