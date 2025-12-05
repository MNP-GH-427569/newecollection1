using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using LMSAPIGen.V1.Models.Response;
using LMSAPIGen.V1.Models.Properties;
using LMSAPIGen.V1.Models.Request;
using LMSAPIGen.V1.Utilities;

namespace LMSAPIGen.V1.Controllers
{
    [TokenValidator]
    [Route("api/v1/[controller]")]
    [Produces("application/json")]
    public class WaiverController : ControllerBase
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();
        EncryptedResponse nwresponse = new EncryptedResponse();
        [HttpGet("GetBranch")]
        public ActionResult<WaiverResponse> GetBranchListForWaiverApproval([FromQuery]WaiverBranchRequest waivebrRequest)
        {
            if (ModelState.IsValid)
            {

                string firmid = generalUtility.DecryptPassword(waivebrRequest.FIRM_ID);


                string Uri = appConfiguration.BaseUrlGen + "v1/Waiver/GetBranch?FIRM_ID=" + Convert.ToInt32(firmid);
                //WaiverResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<WaiverResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
            
        }
        [HttpGet("GetCustomer")]
        public ActionResult<WaiverResponse> GetCustomersForWaiverApproval([FromQuery]WaiverCustRequest waivecRequest)
        {
            if (ModelState.IsValid)
            {

                string firmid = generalUtility.DecryptPassword(waivecRequest.FIRM_ID);
                string BRANCH_ID1 = generalUtility.DecryptPassword(waivecRequest.BRANCH_ID);


                string Uri = appConfiguration.BaseUrlGen + "v1/Waiver/GetCustomer?FIRM_ID=" + Convert.ToInt32(firmid) + "&BRANCH_ID=" + Convert.ToInt32(BRANCH_ID1) + "";
                //WaiverResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<WaiverResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("GetWaiverDetailsForEntry")]
        public ActionResult<WaiverEntryResponse> GetWaiverDetailsForEntry([FromQuery]WaiverEntryRequest waiveRequest)
        {
            if (ModelState.IsValid)
            {


                string firmid = generalUtility.DecryptPassword(waiveRequest.FIRM_ID);
                string BRANCH_ID1 = generalUtility.DecryptPassword(waiveRequest.BRANCH_ID);
                string LoanID = generalUtility.DecryptPassword(waiveRequest.LoanID );


                string Uri = appConfiguration.BaseUrlGen + "v1/Waiver/GetWaiverDetailsForEntry?FIRM_ID=" + Convert.ToInt32(firmid) + "&BRANCH_ID=" + Convert.ToInt32(BRANCH_ID1) + "&LoanID=" + LoanID + "";
                //WaiverEntryResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<WaiverEntryResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("GetWaiverDetails")]
        public ActionResult<WaiverResponse> GetWaiverDetailsForApproval([FromQuery]WaiverRequest waiveRequest)
        {
            if (ModelState.IsValid)
            {


                string firmid = generalUtility.DecryptPassword(waiveRequest.FIRM_ID);
                string BRANCH_ID1 = generalUtility.DecryptPassword(waiveRequest.BRANCH_ID);
                string APPLICATION_ID1 = generalUtility.DecryptPassword(waiveRequest.Application_ID);



                string Uri = appConfiguration.BaseUrlGen + "v1/Waiver/GetWaiverDetails?FIRM_ID=" + Convert.ToInt32(firmid) + "&BRANCH_ID=" + Convert.ToInt32(BRANCH_ID1) + "&APPLICATION_ID=" + Convert.ToInt32(APPLICATION_ID1) + "";
                //WaiverResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<WaiverResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("WaiverApproval")]
        public ActionResult<WaiverResponse> Post([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/Waiver/WaiverApproval";
                //WaiverResponse response = generalUtility.InvokePostHttpClient<WaiverResponse, WaiverPaymentRequest>(waiveRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("PostWaiverDetails")]
        public ActionResult<WaiverPostResponse> PostWaiverDetails([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/Waiver/PostWaiverDetails";
                //WaiverPostResponse response = generalUtility.InvokePostHttpClient<WaiverPostResponse, waiverpostRequest>(waiveRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("GetCommonReason")]
        public ActionResult<ReasonResponse> GetCommonReason([FromQuery]CommonReasonRequest request)
        {
            if (ModelState.IsValid)
            {

                string firmid = generalUtility.DecryptPassword(request.FIRM_ID);
                string PRODUCT_ID1 = generalUtility.DecryptPassword(request.PRODUCT_ID);
                string ReasonId1 = generalUtility.DecryptPassword(request.ReasonId);



                string Uri = appConfiguration.BaseUrlGen + "v1/Waiver/GetCommonReason?FIRM_ID=" + Convert.ToInt32(firmid) + "&PRODUCT_ID=" + Convert.ToInt32(PRODUCT_ID1) + " &ReasonId="+ Convert.ToInt32(ReasonId1);
                //ReasonResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<ReasonResponse>(Uri, null);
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