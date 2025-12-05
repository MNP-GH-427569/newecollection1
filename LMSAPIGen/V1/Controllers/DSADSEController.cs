using System;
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
    [Route("api/v1/DSADSE")]
    public class DSADSEController : Controller
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();
        EncryptedResponse nwresponse = new EncryptedResponse();

        [HttpPost]
        public ActionResult<DSAResponse> Post([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/DSADSE";
                //DSAResponse dsaDseResponse = generalUtility.InvokePostHttpClient<DSAResponse, DSARequest>(dSARequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getDSABranchData")]
        public ActionResult<DSABranchResponse> Get([FromQuery]FirmRequest firmRequest, string dsaID)
        {
            if (ModelState.IsValid)
            {
                string firmid = generalUtility.DecryptPassword(firmRequest.FIRM_ID);
                string dsaID1 = generalUtility.DecryptPassword(dsaID);
                int firmid1 = Convert.ToInt32(firmid);
                int dsaID2 = Convert.ToInt32(dsaID1);
                string Uri = appConfiguration.BaseUrlGen + "v1/DSADSE/getDSABranchData?FIRM_ID=" + firmid1 + "&dsaID=" + dsaID2 + "";
                //DSABranchResponse dsaBranchResponse = generalUtility.InvokeGetHttpClientWithoutRequest<DSABranchResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("UpdateDSA")]
        public ActionResult<DSAResponse> Put([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/DSADSE/UpdateDSA";
                //DSAResponse dsaDseResponse = generalUtility.InvokePostHttpClient<DSAResponse, DSARequest>(dSARequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("DeleteDSA")]
        public ActionResult<DSAResponse> Patch([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/DSADSE/DeleteDSA";
                //DSAResponse dSADSEResponse = generalUtility.InvokePostHttpClient<DSAResponse, DSARequest>(dSARequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getDSAData")]
        public ActionResult<DSAResponse> Get([FromQuery]GeneralRequest generalRequest)
        {
            if (ModelState.IsValid)
            {
                string firmid = generalUtility.DecryptPassword(generalRequest.FIRM_ID);
                string productid = generalUtility.DecryptPassword(generalRequest.PRODUCT_ID);
                int firmid1 = Convert.ToInt32(firmid);
                int productid1 = Convert.ToInt32(productid);
                string Uri = appConfiguration.BaseUrlGen + "v1/DSADSE/getDSAData?FIRM_ID=" + firmid1 + "&PRODUCT_ID=" + productid1 + "";
                //DSAResponse dsaResponse = generalUtility.InvokeGetHttpClientWithoutRequest<DSAResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getDSAAgentData")]
        public ActionResult<DSAAgentResponse> Get()
        {
            if (ModelState.IsValid)
            {
                string Uri = appConfiguration.BaseUrlGen + "v1/DSADSE/getDSAAgentData";
                //DSAAgentResponse dsaBranchResponse = generalUtility.InvokeGetHttpClientWithoutRequest<DSAAgentResponse>(Uri, null);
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
