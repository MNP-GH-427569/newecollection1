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
    [Route("api/v1/ValuationType")]
    public class ValuationTypeController : Controller
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();
        EncryptedResponse nwresponse = new EncryptedResponse();

        [HttpGet]
        public ActionResult<ValuationTypeResponse> Get(string flag, [FromQuery]GeneralRequest generalRequest)
        {
            if (ModelState.IsValid)
            {

                string flag1 = generalUtility.DecryptPassword(flag);
                string firmid = generalUtility.DecryptPassword(generalRequest.FIRM_ID);
                string productid = generalUtility.DecryptPassword(generalRequest.PRODUCT_ID);



                string Uri = appConfiguration.BaseUrlGen + "v1/ValuationType?flag=" + Convert.ToInt32(flag1) + "&FIRM_ID=" + Convert.ToInt32(firmid) + "&PRODUCT_ID=" + Convert.ToInt32(productid) + "";
                //ValuationTypeResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<ValuationTypeResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost]
        public ActionResult<ValuationTypeResponse> Post([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/ValuationType";
                //ValuationTypeResponse response = generalUtility.InvokePostHttpClient<ValuationTypeResponse, ValuationTypeRequest>(valuationTypeRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("UpdateValuationType")]
        public ActionResult<ValuationTypeResponse> Put([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/ValuationType/UpdateValuationType";
                //ValuationTypeResponse response = generalUtility.InvokePostHttpClient<ValuationTypeResponse, ValuationTypeRequest>(valuationTypeRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("DeleteValuationType")]
        public ActionResult<ValuationTypeResponse> Patch([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/ValuationType/DeleteValuationType";
                //ValuationTypeResponse response = generalUtility.InvokePostHttpClient<ValuationTypeResponse, ValuationTypeRequest>(valuationTypeRequest, Uri);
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
