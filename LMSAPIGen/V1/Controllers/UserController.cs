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
    [Route("api/v1/UserMaster")]
    public class UserController : Controller
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();
        EncryptedResponse nwresponse = new EncryptedResponse();
        [HttpGet("getUserData")]
        public ActionResult<UserMasterResponse> Get(string flag, [FromQuery]GeneralRequest generalRequest)
        {
            if (ModelState.IsValid)
            {

                string flag1 = generalUtility.DecryptPassword(flag);
                string firmid = generalUtility.DecryptPassword(generalRequest.FIRM_ID);
                string productid = generalUtility.DecryptPassword(generalRequest.PRODUCT_ID);


                string Uri = appConfiguration.BaseUrlGen + "v1/UserMaster/getUserData?flag=" + Convert.ToInt32(flag1) + "&FIRM_ID=" + Convert.ToInt32(firmid) + "&PRODUCT_ID=" + Convert.ToInt32(productid) + "";
                //UserMasterResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<UserMasterResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getUserRoleDetails")]
        public ActionResult<UserMasterResponse> Get(string user_id, string productId)
        {
            if (ModelState.IsValid)
            {

                string user_id1 = generalUtility.DecryptPassword(user_id);
                string productId1 = generalUtility.DecryptPassword(productId);


                string Uri = appConfiguration.BaseUrlGen + "v1/UserMaster/getUserRoleDetails?user_id=" + Convert.ToInt32(user_id1) + "&productId="+ Convert.ToInt32(productId1) + "";
                //UserMasterResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<UserMasterResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getCategory")]
        public ActionResult<UserCategoryResponse> GetCategory()
        {
            if (ModelState.IsValid)
            {
                string Uri = appConfiguration.BaseUrlGen + "v1/UserMaster/getCategory";
                //UserCategoryResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<UserCategoryResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpGet("getCategoryDetails")]
        public ActionResult<UserCategoryResponse> GetCategoryDetails([FromQuery]UserCategoryRequest Request)
        {
            if (ModelState.IsValid)
            {

                string categoryID1 = generalUtility.DecryptPassword(Request.categoryID);
                string firmid = generalUtility.DecryptPassword(Request.FIRM_ID);
                string PRODUCT_ID = generalUtility.DecryptPassword(Request.PRODUCT_ID);


            
                string Uri = appConfiguration.BaseUrlGen + "v1/UserMaster/getCategoryDetails?categoryID=" + Convert.ToInt32(categoryID1) + "&FIRM_ID="+ Convert.ToInt32(firmid) + "&PRODUCT_ID="+ Convert.ToInt32(PRODUCT_ID) + "";
                //UserCategoryResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<UserCategoryResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost]
        public ActionResult<UserMasterResponse> Post([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/UserMaster";
                //UserMasterResponse response = generalUtility.InvokePostHttpClient<UserMasterResponse, UserMasterRequest>(userMasterRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("UpdateUserMaster")]
        public ActionResult<UserMasterResponse> Put([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/UserMaster/UpdateUserMaster";
                //UserMasterResponse response = generalUtility.InvokePostHttpClient<UserMasterResponse, UserMasterRequest>(userMasterRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("DeleteUserMaster")]
        public ActionResult<UserMasterResponse> Patch([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/UserMaster/DeleteUserMaster";
                //UserMasterResponse response = generalUtility.InvokePostHttpClient<UserMasterResponse, UserMasterRequest>(userMasterRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getUserid")]
        public ActionResult<UserMasterResponse1> GetZ(UserMasterRequest1 userMasterRequest)
        {
            if (ModelState.IsValid)
            {

                string EMP_CODE1 = generalUtility.DecryptPassword(userMasterRequest.EMP_CODE );


                string Uri = appConfiguration.BaseUrlGen + "v1/UserMaster/getUserid?EMP_CODE=" + EMP_CODE1 + "";
                //UserMasterResponse1 response = generalUtility.InvokeGetHttpClientWithoutRequest<UserMasterResponse1>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}
