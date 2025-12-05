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
    [Route("api/v1/UserLinkMaster")]
    public class UserLinkController : Controller
    {
        GeneralUtility generalUtility = new GeneralUtility();

        AppConfiguration appConfiguration = new AppConfiguration();
        EncryptedResponse nwresponse = new EncryptedResponse();
        [HttpGet("getUserLinkData")]
        public ActionResult<UserLinkResponse> Get([FromQuery]GeneralRequest generalRequest)
        {
            if (ModelState.IsValid)
            {

                string firmid = generalUtility.DecryptPassword(generalRequest.FIRM_ID);
                string productid = generalUtility.DecryptPassword(generalRequest.PRODUCT_ID);



                string Uri = appConfiguration.BaseUrlGen + "v1/UserLinkMaster/getUserLinkData?FIRM_ID=" + Convert.ToInt32(firmid) + "&PRODUCT_ID=" + Convert.ToInt32(productid) + "";
                //UserLinkResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<UserLinkResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getFunctionEventDetails")]
        public ActionResult<UserLinkResponse> Get(string function_id, [FromQuery] GeneralRequest generalRequest)
        {
            if (ModelState.IsValid)
            {

                string function_id1 = generalUtility.DecryptPassword(function_id);
                string firmid = generalUtility.DecryptPassword(generalRequest.FIRM_ID);
                string productid = generalUtility.DecryptPassword(generalRequest.PRODUCT_ID);


                string Uri = appConfiguration.BaseUrlGen + "v1/UserLinkMaster/getFunctionEventDetails?function_id=" + Convert.ToInt32(function_id1) + "&FIRM_ID=" + Convert.ToInt32(firmid) + "&PRODUCT_ID=" + Convert.ToInt32(productid) + "";
                //UserLinkResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<UserLinkResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getFieldRangeDetails")]
        public ActionResult<UserLinkResponse> Get(string functionID, string fieldID, [FromQuery]FirmRequest firmRequest, string flag)
        {
            if (ModelState.IsValid)
            {

                string function_id1 = generalUtility.DecryptPassword(functionID);
                string fieldID1 = generalUtility.DecryptPassword(fieldID);
                string flag1 = generalUtility.DecryptPassword(flag);
                string firmid = generalUtility.DecryptPassword(firmRequest.FIRM_ID);

                string Uri = appConfiguration.BaseUrlGen + "v1/UserLinkMaster/getFieldRangeDetails?functionID=" + Convert.ToInt32(function_id1) + "&fieldID=" + Convert.ToInt32(fieldID1) + "&FIRM_ID="+ Convert.ToInt32(firmid) + "&flag=" + Convert.ToInt32(flag1) + "";
                //UserLinkResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<UserLinkResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getUserLinkMasterData")]
        public ActionResult<UserLinkResponse> Get(string function_event_ID, [FromQuery] GeneralRequest generalRequest,string notification_type)
        {
            if (ModelState.IsValid)
            {

                string function_event_ID1 = generalUtility.DecryptPassword(function_event_ID);
                string notification_type1 = generalUtility.DecryptPassword(notification_type);
                string firmid = generalUtility.DecryptPassword(generalRequest.FIRM_ID);
                string PRODUCT_ID1 = generalUtility.DecryptPassword(generalRequest.PRODUCT_ID);


                string Uri = appConfiguration.BaseUrlGen + "v1/UserLinkMaster/getUserLinkMasterData?function_event_ID=" + Convert.ToInt32(function_event_ID1) + "&FIRM_ID=" + Convert.ToInt32(firmid) + "&PRODUCT_ID=" + Convert.ToInt32(PRODUCT_ID1) + "&notification_type=" + Convert.ToInt32(notification_type1) + "";
                //UserLinkResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<UserLinkResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getUserLinkDtlData")]
        public ActionResult<UserLinkResponse> Get1(string userLinkID, [FromQuery]GeneralRequest generalRequest, string type)
        {
            if (ModelState.IsValid)
            {

                string userLinkID1 = generalUtility.DecryptPassword(userLinkID);
                string type1 = generalUtility.DecryptPassword(type);
                string firmid = generalUtility.DecryptPassword(generalRequest.FIRM_ID);
                string PRODUCT_ID1 = generalUtility.DecryptPassword(generalRequest.PRODUCT_ID);



                string Uri = appConfiguration.BaseUrlGen + "v1/UserLinkMaster/getUserLinkDtlData?userLinkID=" + Convert.ToInt32(userLinkID1) + "&FIRM_ID=" + Convert.ToInt32(firmid) + "&PRODUCT_ID=" + Convert.ToInt32(PRODUCT_ID1) + "&type=" + type1 + "";
                //UserLinkResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<UserLinkResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost]
        public ActionResult<UserLinkResponse> Post([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/UserLinkMaster";
                //UserLinkResponse response = generalUtility.InvokePostHttpClient<UserLinkResponse, UserLinkRequest>(userLinkRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("UpdateUserLinkMaster")]
        public ActionResult<UserLinkResponse> Put([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/UserLinkMaster/UpdateUserLinkMaster";
                //UserLinkResponse response = generalUtility.InvokePostHttpClient<UserLinkResponse, UserLinkRequest>(userLinkRequest, Uri);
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
