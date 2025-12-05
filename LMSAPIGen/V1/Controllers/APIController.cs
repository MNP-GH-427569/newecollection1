using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

using LMSAPIGen.V1.Models.Properties;
using LMSAPIGen.V1.Models.Request;
using LMSAPIGen.V1.Utilities;
using LMSAPIGen.V1.Models.Response;
using System;

namespace LMSAPIGen.V1.Controllers
{
    [Produces("application/json")]
    [Route("api/v1/APIS")]
    public class APIController : Controller
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();
        [HttpGet]
        public ActionResult<APIResponse> Get([FromQuery]FirmRequest firmRequest, string apiID, APIRequest aPIRequest)
        {
            EncryptedResponse nwresponse = new EncryptedResponse();
            if (ModelState.IsValid)
            {
                string FIRM_ID1 = generalUtility.DecryptPassword(firmRequest.FIRM_ID);
                string apiID1 = generalUtility.DecryptPassword(apiID);
                string DATA1 = generalUtility.DecryptPassword(aPIRequest. DATA);
                string WHERE_DATA1 = generalUtility.DecryptPassword(aPIRequest. WHERE_DATA);

                string Uri = appConfiguration.BaseUrlGen + "v1/APIS?FIRM_ID=" + FIRM_ID1 + "&WHERE_DATA=" +WHERE_DATA1+ "&DATA=" + DATA1 + "&apiID=" +Convert.ToInt32(apiID1) + "";
                //  APIResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<APIResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost]
        public ActionResult<APIResponse> Post([FromBody]EncryptedRequest Request, string apiID)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string apiID1 = generalUtility.DecryptPassword(apiID);
                 

                string Uri = appConfiguration.BaseUrlGen + "v1/APIS?apiID=" +Convert.ToInt32( apiID1) + "";
                // APIResponse response = generalUtility.InvokePostHttpClient<APIResponse, APIRequest>(aPIRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("UpdateAPIS")]
        public ActionResult<APIResponse> Put([FromBody]EncryptedRequest Request, string apiID)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string apiID1 = generalUtility.DecryptPassword(apiID);

                string Uri = appConfiguration.BaseUrlGen + "v1/APIS/UpdateAPIS?apiID=" + Convert.ToInt32(apiID1) + "";
                //  APIResponse response = generalUtility.InvokePostHttpClient<APIResponse, APIRequest>(aPIRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("DeleteAPIS")]
        public ActionResult<APIResponse> Patch([FromBody]EncryptedRequest Request, string apiID)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string apiID1 = generalUtility.DecryptPassword(apiID);

                string Uri = appConfiguration.BaseUrlGen + "v1/APIS/DeleteAPIS?apiID=" + Convert.ToInt32(apiID1) + "";
                // APIResponse response = generalUtility.InvokePostHttpClient<APIResponse, APIRequest>(aPIRequest, Uri);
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
