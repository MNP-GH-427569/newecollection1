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
    [Route("api/v1/DeviationApprovalLink")]
    public class DeviationApprovalLinkController : Controller
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();
        EncryptedResponse nwresponse = new EncryptedResponse();
        [HttpGet("getDeviationApprovalData")]
        public ActionResult<DeviationApprovalPerResponse> Get([FromQuery]GeneralRequest generalRequest)
        {
            if (ModelState.IsValid)
            {
                string firmid = generalUtility.DecryptPassword(generalRequest.FIRM_ID);
                string productid = generalUtility.DecryptPassword(generalRequest.PRODUCT_ID);
                int firmid1 = Convert.ToInt32(firmid);
                int productid1 = Convert.ToInt32(productid);
                string Uri = appConfiguration.BaseUrlGen + "v1/DeviationApprovalLink/getDeviationApprovalData?FIRM_ID=" + firmid1 + "&PRODUCT_ID=" + productid1 + "";
                //DeviationApprovalPerResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<DeviationApprovalPerResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);

                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getDeviationApprDtlData")]
        public ActionResult<DeviationApprovalPerResponse> Get(string policyID, string approvalLevel, [FromQuery] GeneralRequest generalRequest)
        {
            if (ModelState.IsValid)
            {
                string policyID1 = generalUtility.DecryptPassword(policyID);
                string approvalLevel1 = generalUtility.DecryptPassword(approvalLevel);
                string firmid = generalUtility.DecryptPassword(generalRequest.FIRM_ID);
                string productid = generalUtility.DecryptPassword(generalRequest.PRODUCT_ID);
                int policyID2 = Convert.ToInt32(policyID1);                
                int firmid1 = Convert.ToInt32(firmid);
                int productid1 = Convert.ToInt32(productid);
                string Uri = appConfiguration.BaseUrlGen + "v1/DeviationApprovalLink/getDeviationApprDtlData?policyID=" + policyID2 + "&approvalLevel=" + approvalLevel1 + "&FIRM_ID=" + firmid1 + "&PRODUCT_ID=" + productid1 + "";
                //DeviationApprovalPerResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<DeviationApprovalPerResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getDeviationAssigneeData")]
        public ActionResult<DeviationApprovalPerResponse> getDeviationAssigneeData(string policyID, string approvalLevel, [FromQuery]GeneralRequest _generalRequest)
        {
            if (ModelState.IsValid)
            {
                string policyID1 = generalUtility.DecryptPassword(policyID);
                string approvalLevel1 = generalUtility.DecryptPassword(approvalLevel);
                string firmid = generalUtility.DecryptPassword(_generalRequest.FIRM_ID);
                string productid = generalUtility.DecryptPassword(_generalRequest.PRODUCT_ID);
                int policyID2 = Convert.ToInt32(policyID1);
                int firmid1 = Convert.ToInt32(firmid);
                int productid1 = Convert.ToInt32(productid);
                string Uri = appConfiguration.BaseUrlGen + "v1/DeviationApprovalLink/getDeviationAssigneeData?policyID=" + policyID2 + "&approvalLevel=" + approvalLevel1 + "&FIRM_ID=" + firmid1 + "&PRODUCT_ID=" + productid1 + "";
                //DeviationApprovalPerResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<DeviationApprovalPerResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost]
        public ActionResult<DeviationApprovalPerResponse> Post([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/DeviationApprovalLink";
                //DeviationApprovalPerResponse response = generalUtility.InvokePostHttpClient<DeviationApprovalPerResponse, DeviationApprovalPerRequest>(deviationApprovalPerRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("UpdateDeviationApprLinkData")]
        public ActionResult<DeviationApprovalPerResponse> Put([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/DeviationApprovalLink/UpdateDeviationApprLinkData";
                //DeviationApprovalPerResponse response = generalUtility.InvokePostHttpClient<DeviationApprovalPerResponse, DeviationApprovalPerRequest>(deviationApprovalPerRequest, Uri);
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
