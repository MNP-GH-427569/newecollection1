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
    [Produces("application/json")]
    [Route("api/v1/UserFieldLinkMaster")]
    public class UserFieldLinkController : Controller
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();
        EncryptedResponse nwresponse = new EncryptedResponse();
        [HttpGet("getUserFieldLinkData")]
        public ActionResult<UserFieldLinkResponse> Get([FromQuery]GeneralRequest generalRequest)
        {
            if (ModelState.IsValid)
            {

                string firmid = generalUtility.DecryptPassword(generalRequest.FIRM_ID);
                string PRODUCT_ID1 = generalUtility.DecryptPassword(generalRequest.PRODUCT_ID);


                string Uri = appConfiguration.BaseUrlGen + "v1/UserFieldLinkMaster/getUserFieldLinkData?FIRM_ID=" + Convert.ToInt32(firmid) + "&PRODUCT_ID=" + Convert.ToInt32(PRODUCT_ID1) + "";
                //UserFieldLinkResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<UserFieldLinkResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getFunctionEventDetails")]
        public ActionResult<UserFieldLinkResponse> Get(string function_id, [FromQuery] GeneralRequest generalRequest)
        {
            if (ModelState.IsValid)
            {

                string function_id1 = generalUtility.DecryptPassword(function_id);
                string firmid = generalUtility.DecryptPassword(generalRequest.FIRM_ID);
                string PRODUCT_ID1 = generalUtility.DecryptPassword(generalRequest.PRODUCT_ID);


                string Uri = appConfiguration.BaseUrlGen + "v1/UserFieldLinkMaster/getFunctionEventDetails?function_id="+ Convert.ToInt32(function_id1) + "&FIRM_ID=" + Convert.ToInt32(firmid) + "&PRODUCT_ID=" + Convert.ToInt32(PRODUCT_ID1) + "";
                //UserFieldLinkResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<UserFieldLinkResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getFieldRangeDetails")]
        public ActionResult<UserFieldLinkResponse> Get(string functionID,string fieldID, [FromQuery] FirmRequest firmRequest, string flag)
        {
            if (ModelState.IsValid)
            {

                string function_id1 = generalUtility.DecryptPassword(functionID);
                string fieldID1 = generalUtility.DecryptPassword(fieldID);
                string flag1 = generalUtility.DecryptPassword(flag);
                string firmid = generalUtility.DecryptPassword(firmRequest.FIRM_ID);

                string Uri = appConfiguration.BaseUrlGen + "v1/UserFieldLinkMaster/getFieldRangeDetails?function_id=" + Convert.ToInt32(function_id1) + "&fieldID=" + Convert.ToInt32(fieldID1) + "&FIRM_ID=" + Convert.ToInt32(firmid) + "&flag="+ Convert.ToInt32(flag1) + "";
                //UserFieldLinkResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<UserFieldLinkResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getUserFieldLinkMasterData")]
        public ActionResult<UserFieldLinkResponse> Get(string function_event_ID, [FromQuery] GeneralRequest generalRequest,string flag)
        {
            if (ModelState.IsValid)
            {

                string function_event_ID1 = generalUtility.DecryptPassword(function_event_ID);
                string flag1 = generalUtility.DecryptPassword(flag);
                string firmid = generalUtility.DecryptPassword(generalRequest.FIRM_ID);
                string PRODUCT_ID1 = generalUtility.DecryptPassword(generalRequest.PRODUCT_ID);


                string Uri = appConfiguration.BaseUrlGen + "v1/UserFieldLinkMaster/getUserFieldLinkMasterData?function_event_ID=" + Convert.ToInt32(function_event_ID1) + "&FIRM_ID=" + Convert.ToInt32(firmid) + "&PRODUCT_ID=" + Convert.ToInt32(PRODUCT_ID1) + "&flag=" + Convert.ToInt32(flag1) + "";
                //UserFieldLinkResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<UserFieldLinkResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getUserFieldLinkDtlData")]
        public ActionResult<UserFieldLinkResponse> Get1(string userLinkID, [FromQuery] GeneralRequest generalRequest, string type)
        {
            if (ModelState.IsValid)
            {

                string userLinkID1 = generalUtility.DecryptPassword(userLinkID);
                string type1 = generalUtility.DecryptPassword(type);
                string firmid = generalUtility.DecryptPassword(generalRequest.FIRM_ID);
                string PRODUCT_ID1 = generalUtility.DecryptPassword(generalRequest.PRODUCT_ID);



                string Uri = appConfiguration.BaseUrlGen + "v1/UserFieldLinkMaster/getUserFieldLinkDtlData?userLinkID=" + Convert.ToInt32(userLinkID1) + "&FIRM_ID=" + Convert.ToInt32(firmid) + "&PRODUCT_ID=" + Convert.ToInt32(PRODUCT_ID1) + "&type=" + type1 + "";
                //UserFieldLinkResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<UserFieldLinkResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost]
        public ActionResult<UserFieldLinkResponse> Post([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/UserFieldLinkMaster";
                //UserFieldLinkResponse response = generalUtility.InvokePostHttpClient<UserFieldLinkResponse, UserFieldLinkRequest>(userFieldLinkRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);

            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("UpdateUserFieldLinkMaster")]
        public ActionResult<UserFieldLinkResponse> Put([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/UserFieldLinkMaster/UpdateUserFieldLinkMaster";
                //UserFieldLinkResponse response = generalUtility.InvokePostHttpClient<UserFieldLinkResponse, UserFieldLinkRequest>(userFieldLinkRequest, Uri);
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
