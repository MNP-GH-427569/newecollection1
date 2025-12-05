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
    [Route("api/v1/IdentityType")]
    public class IdentityTypeController : Controller
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();
        EncryptedResponse nwresponse = new EncryptedResponse();


        [HttpGet("getIdentityType")]
        public ActionResult<IdentityTypeResponse> Get([FromQuery]FirmRequest firmRequest,string flag)
        {
            if (ModelState.IsValid)
            {
                string firmid = generalUtility.DecryptPassword(firmRequest.FIRM_ID);
                string flag1 = generalUtility.DecryptPassword(flag);
                int firmid1 = Convert.ToInt32(firmid);
                int flag2 = Convert.ToInt32(flag1);
                string Uri = appConfiguration.BaseUrlGen + "v1/IdentityType/getIdentityType?FIRM_ID=" + firmid1 +  "&flag=" + flag2 + "";
                //IdentityTypeResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<IdentityTypeResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getIdentityTypeDetails")]
        public ActionResult<IdentityTypeResponse> Get(string identityTypeID)
        {
            if (ModelState.IsValid)
            {
                string identityTypeID1 = generalUtility.DecryptPassword(identityTypeID);
                int identityTypeID2 = Convert.ToInt32(identityTypeID1);

                string Uri = appConfiguration.BaseUrlGen + "v1/IdentityType/getIdentityTypeDetails?identityTypeID=" + identityTypeID2 + "";
                //IdentityTypeResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<IdentityTypeResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }    
        [HttpPost]
        public ActionResult<IdentityTypeResponse> Post([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/IdentityType";
                //IdentityTypeResponse response = generalUtility.InvokePostHttpClient<IdentityTypeResponse, IdentityTypeRequest>(identityTypeRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("UpdateIdentityType")]
        public ActionResult<IdentityTypeResponse> Put([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/IdentityType/UpdateAssetModels";
                //IdentityTypeResponse response = generalUtility.InvokePostHttpClient<IdentityTypeResponse, IdentityTypeRequest>(identityTypeRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("DeleteIdentityType")]
        public ActionResult<IdentityTypeResponse> Patch([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/IdentityType/DeleteIdentityType";
                //IdentityTypeResponse response = generalUtility.InvokePostHttpClient<IdentityTypeResponse, IdentityTypeRequest>(identityTypeRequest, Uri);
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


