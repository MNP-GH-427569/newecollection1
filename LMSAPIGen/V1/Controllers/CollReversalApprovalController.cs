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
    [Route("api/v1/CollReversalApproval")]
    public class CollReversalApprovalController : Controller
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();
        EncryptedResponse nwresponse = new EncryptedResponse();
        [HttpGet("getCollRequestData")]
        public ActionResult<CollRequestDataResponse> Get([FromQuery]CollRequestDataRequest collRequestDataRequest)
        {
            if (ModelState.IsValid)
            {
                string firmid = generalUtility.DecryptPassword(collRequestDataRequest.FIRM_ID);
                string productid = generalUtility.DecryptPassword(collRequestDataRequest.Product_ID);
                string branchid = generalUtility.DecryptPassword(collRequestDataRequest.BRANCH_ID);
                string UserId1 = generalUtility.DecryptPassword(collRequestDataRequest.UserId);
                string function_id = generalUtility.DecryptPassword(collRequestDataRequest.FunctionID);
                int firmid1 = Convert.ToInt32(firmid);
                int productid1 = Convert.ToInt32(productid);
                int branchid1 = Convert.ToInt32(branchid);
                int function_id1 = Convert.ToInt32(function_id);
                string Uri = appConfiguration.BaseUrlGen + "v1/CollReversalApproval/getCollRequestData?FIRM_ID=" + firmid1 + "&PRODUCT_ID=" + productid1 + "&BRANCH_ID=" + branchid1 + "&UserId=" + UserId1 + "&FunctionID=" + function_id1 + "";
                //CollRequestDataResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<CollRequestDataResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost]
        public ActionResult<CollectionReversalResponse> Post([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/CollReversalApproval";
                //CollectionReversalResponse response = generalUtility.InvokePostHttpClient<CollectionReversalResponse, CollReversalApprovalRequest>(collReversalApprovalRequest, Uri);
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
