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
    [Route("api/v1/SubIndustries")]
    public class SubIndustryController:Controller
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();
        EncryptedResponse nwresponse = new EncryptedResponse();
        [HttpGet]
        public ActionResult<SubIndustryResponse> Get([FromQuery]FirmRequest firmRequest,string flag)
        {
            if (ModelState.IsValid)
            {

                string firmid = generalUtility.DecryptPassword(firmRequest.FIRM_ID);


                string Uri = appConfiguration.BaseUrlGen + "v1/SubIndustries?FIRM_ID=" + Convert.ToInt32(firmid) + "";
                //SubIndustryResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<SubIndustryResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost]
        public ActionResult<SubIndustryResponse> Post([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/SubIndustries";
                //SubIndustryResponse response = generalUtility.InvokePostHttpClient<SubIndustryResponse, SubIndustryRequest>(subindustryRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("UpdateSubIndustries")]
        public ActionResult<IndustryResponse> Put([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/SubIndustries/UpdateSubIndustries";
                //IndustryResponse response = generalUtility.InvokePostHttpClient<IndustryResponse, SubIndustryRequest>(subindustryRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("DeleteSubIndustries")]
        public ActionResult<IndustryResponse> Patch([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/SubIndustries/DeleteSubIndustries";
                //IndustryResponse response = generalUtility.InvokePostHttpClient<IndustryResponse, SubIndustryRequest>(subindustryRequest, Uri);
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
