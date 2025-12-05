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
    [Route("api/v1/ViabilityChk")]
    public class ViabilityChkController : Controller
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();
        EncryptedResponse nwresponse = new EncryptedResponse();
        [HttpGet("getFleetDetails")]
        public ActionResult<ViabilityChkResponse> Get([FromQuery]GeneralRequest generalRequest,string applicationID)
        {
            if (ModelState.IsValid)
            {

                string applicationID1 = generalUtility.DecryptPassword(applicationID);
                string firmid = generalUtility.DecryptPassword(generalRequest.FIRM_ID);
                string productid = generalUtility.DecryptPassword(generalRequest.PRODUCT_ID);



                string Uri = appConfiguration.BaseUrlGen + "v1/ViabilityChk/getFleetDetails?FIRM_ID=" + Convert.ToInt32(firmid) + "&PRODUCT_ID=" + Convert.ToInt32(productid) + "&applicationID=" + Convert.ToInt32(applicationID1) + "";
                //ViabilityChkResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<ViabilityChkResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }       
        [HttpPost]
        public ActionResult<ViabilityChkResponse> Post([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/ViabilityChk";
                //ViabilityChkResponse response = generalUtility.InvokePostHttpClient<ViabilityChkResponse, ViabilityChkRequest>(viabilityChkRequest, Uri);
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
