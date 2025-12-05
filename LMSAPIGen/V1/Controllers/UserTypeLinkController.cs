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
    [Route("api/v1/UserLink")]
    public class UserTypeLinkController: Controller
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();
        EncryptedResponse nwresponse = new EncryptedResponse(); 
        [HttpGet]
        public ActionResult<UserTypeLinkResponse> Get([FromQuery]GeneralRequest generalRequest)
        {
            if (ModelState.IsValid)
            {

                string firmid = generalUtility.DecryptPassword(generalRequest.FIRM_ID);
                string productid = generalUtility.DecryptPassword(generalRequest.PRODUCT_ID);


                string Uri = appConfiguration.BaseUrlGen + "v1/UserLink?FIRM_ID=" + Convert.ToInt32(firmid) + "&PRODUCT_ID=" + Convert.ToInt32(productid) + "";
                //UserTypeLinkResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<UserTypeLinkResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getUserTypeLinkDetails")]
        public ActionResult<UserTypeLinkResponse> Get([FromQuery]TypeRequest typeRequest, GeneralRequest generalRequest)
        {
            if (ModelState.IsValid)
            {

                string TYPE_ID1 = generalUtility.DecryptPassword(typeRequest. TYPE_ID);
                string TABLE_NAME1 = generalUtility.DecryptPassword(typeRequest. TABLE_NAME );
                string DISPLAY_FIELD1 = generalUtility.DecryptPassword(typeRequest. DISPLAY_FIELD );
                string VALUE_FIELD1 = generalUtility.DecryptPassword(typeRequest.VALUE_FIELD );
                string FIRM_ID1 = generalUtility.DecryptPassword(generalRequest.FIRM_ID );
                string PRODUCT_ID1 = generalUtility.DecryptPassword(generalRequest.PRODUCT_ID);


                string Uri = appConfiguration.BaseUrlGen + "v1/UserLink/getUserTypeLinkDetails?TYPE_ID="+ Convert.ToInt32(TYPE_ID1) + "&TABLE_NAME=" + TABLE_NAME1 + "&DISPLAY_FIELD=" + DISPLAY_FIELD1 + "&VALUE_FIELD=" + VALUE_FIELD1 + "&FIRM_ID=" + Convert.ToInt32(FIRM_ID1) + "&PRODUCT_ID=" + Convert.ToInt32(PRODUCT_ID1) + "";
                //UserTypeLinkResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<UserTypeLinkResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getLinkDetails")]
        public ActionResult<UserTypeLinkResponse> Get(string userID, [FromQuery] GeneralRequest generalRequest)
        {
            if (ModelState.IsValid)
            {

                string userID1 = generalUtility.DecryptPassword(userID);
                string firmid = generalUtility.DecryptPassword(generalRequest.FIRM_ID);
                string productid = generalUtility.DecryptPassword(generalRequest.PRODUCT_ID);


                string Uri = appConfiguration.BaseUrlGen + "v1/UserLink/getLinkDetails?userID=" + userID1 + "&FIRM_ID=" + Convert.ToInt32(firmid) + "&PRODUCT_ID=" + Convert.ToInt32(productid) + "";
                //UserTypeLinkResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<UserTypeLinkResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost]
        public ActionResult<UserTypeLinkResponse> Post([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/UserLink";
                //UserTypeLinkResponse response = generalUtility.InvokePostHttpClient<UserTypeLinkResponse, UserTypeLinkRequest>(userTypeLinkRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("UpdateUserLink")]
        public ActionResult<UserTypeLinkResponse> Put([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/UserLink/UpdateUserLink";
                //UserTypeLinkResponse response = generalUtility.InvokePostHttpClient<UserTypeLinkResponse, UserTypeLinkRequest>(userTypeLinkRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("UpdateUserBranch")]
        public ActionResult<UserTypeLinkResponse> UpdateUserBranch([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/UserLink/UpdateUserBranch";
                //UserTypeLinkResponse response = generalUtility.InvokePostHttpClient<UserTypeLinkResponse, UserBranchLinkRequest>(userBranchLinkRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("UpdateUserBranchRequest")]
        public ActionResult<UserTypeLinkResponse> UpdateUserBranchRequest([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/UserLink/UpdateUserBranchRequest";
                //UserTypeLinkResponse response = generalUtility.InvokePostHttpClient<UserTypeLinkResponse, UserBranchLinkApprovalRequest>(userBranchLinkRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getBranchesForCreditAllocation")]
        public ActionResult<BranchMasterResponse> getBranchesForCreditAllocation(string userID, GeneralRequest generalRequest)
        {
            if (ModelState.IsValid)
            {


                string userID1 = generalUtility.DecryptPassword(userID);
                string firmid = generalUtility.DecryptPassword(generalRequest.FIRM_ID);
                string productid = generalUtility.DecryptPassword(generalRequest.PRODUCT_ID);


                string Uri = appConfiguration.BaseUrlGen + "v1/UserLink/getBranchesForCreditAllocation?userID=" + userID1 + "&FIRM_ID=" + Convert.ToInt32(firmid) + "&PRODUCT_ID=" + Convert.ToInt32(productid) + "";
                //BranchMasterResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<BranchMasterResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getrCreditAllocationRequestDetails")]
        public ActionResult<UserBranchLinkResponse> getrCreditAllocationRequestDetails(string userID, GeneralRequest generalRequest,string reqid)
        {
            if (ModelState.IsValid)
            {


                string userID1 = generalUtility.DecryptPassword(userID);
                string reqid1 = generalUtility.DecryptPassword(reqid);
                string firmid = generalUtility.DecryptPassword(generalRequest.FIRM_ID);
                string productid = generalUtility.DecryptPassword(generalRequest.PRODUCT_ID);


                string Uri = appConfiguration.BaseUrlGen + "v1/UserLink/getrCreditAllocationRequestDetails?userID=" + userID1 + "&FIRM_ID=" + Convert.ToInt32(firmid) + "&PRODUCT_ID=" + Convert.ToInt32(productid) + "&reqid=" + reqid1 + "";
                //UserBranchLinkResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<UserBranchLinkResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getCreditAllocationRequestForApproval")]
        public ActionResult<UserBranchLinkResponse> getCreditAllocationRequestForApproval(GeneralRequest generalRequest)
        {
            if (ModelState.IsValid)
            { 


                string firmid = generalUtility.DecryptPassword(generalRequest.FIRM_ID);
                string productid = generalUtility.DecryptPassword(generalRequest.PRODUCT_ID);


                string Uri = appConfiguration.BaseUrlGen + "v1/UserLink/getCreditAllocationRequestForApproval?FIRM_ID=" + Convert.ToInt32(firmid) + "&PRODUCT_ID=" + Convert.ToInt32(productid) + "";
                //UserBranchLinkResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<UserBranchLinkResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPost("UserIDwiseBranchAllocation")]
        public ActionResult<UserTypeLinkResponse> UserwiseBranchAllocation([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/UserLink/UserIDwiseBranchAllocation";
                //UserTypeLinkResponse response = generalUtility.InvokePostHttpClient<UserTypeLinkResponse, UserBranchLinkRequest>(userBranchLinkRequest, Uri);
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
