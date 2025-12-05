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
    [Route("api/v1/FleetDetails")]
    public class FleetDetailsController : Controller
    {

        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();
        EncryptedResponse nwresponse = new EncryptedResponse();
        [HttpGet("getFleetDetails")]
        public ActionResult<FleetDetailsResponse> Get([FromQuery]GeneralRequest generalRequest,string applicationID)
        {
            if (ModelState.IsValid)
            {
                string firmid = generalUtility.DecryptPassword(generalRequest.FIRM_ID);
                string productid = generalUtility.DecryptPassword(generalRequest.PRODUCT_ID);
                string applicationID1 = generalUtility.DecryptPassword(applicationID);
                int firmid1 = Convert.ToInt32(firmid);
                int productid1 = Convert.ToInt32(productid);
                int applicationID2 = Convert.ToInt32(applicationID1);
                string Uri = appConfiguration.BaseUrlGen + "v1/FleetDetails/getFleetDetails?FIRM_ID=" + firmid1 + "&PRODUCT_ID=" + productid1 + "&applicationID=" + applicationID2 + "";
                //FleetDetailsResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<FleetDetailsResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }       
        [HttpPost]
        public ActionResult<FleetDetailsResponse> Post([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/FleetDetails";
                //FleetDetailsResponse response = generalUtility.InvokePostHttpClient<FleetDetailsResponse, FleetDetailsRequest>(fleetDetailsRequest, Uri);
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
