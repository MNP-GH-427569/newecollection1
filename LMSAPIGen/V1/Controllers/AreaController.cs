using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

using LMSAPIGen.V1.Models.Request;
using LMSAPIGen.V1.Utilities;

using LMSAPIGen.V1.Models.Response;
using System;

namespace LMSAPIGen.V1.Controllers
{
    [TokenValidator]
    [Produces("application/json")]
    [Route("api/v1/Area")]
    public class AreaController : Controller
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();
        [HttpGet("getArea")]
        public ActionResult<AreaMasterResponse> Get(string flag, [FromQuery]GeneralRequest generalRequest)
        {
            EncryptedResponse nwresponse = new EncryptedResponse();
            if (ModelState.IsValid)
            {
                string flag1 = generalUtility.DecryptPassword(flag);
                string firmid = generalUtility.DecryptPassword(generalRequest.FIRM_ID);
                string productid = generalUtility.DecryptPassword(generalRequest.PRODUCT_ID);
                string Uri = appConfiguration.BaseUrlGen + "v1/Area/getArea?flage=" + Convert.ToInt32(flag1) + "&FIRM_ID=" + Convert.ToInt32(firmid) + "&PRODUCT_ID=" + Convert.ToInt32(productid) + "";
                //AreaMasterResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<AreaMasterResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getAreaDetails")]
        public ActionResult<AreaMasterResponse> Get(string areaID)
        {
            EncryptedResponse nwresponse = new EncryptedResponse();
            if (ModelState.IsValid)
            {
                string areaID1 = generalUtility.DecryptPassword(areaID);
                string Uri = appConfiguration.BaseUrlGen + "v1/Area/getAreaDetails?areaID=" + Convert.ToInt32(areaID1) + "";
                //AreaMasterResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<AreaMasterResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee); ;
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPost("AreaMaster")]
        public ActionResult<AreaMasterResponse> Post([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/Area/AreaMaster";
                //AreaMasterResponse response = generalUtility.InvokePostHttpClient<AreaMasterResponse, AreaMasterRequest>(AreaMasterResponse, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);

            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("UpdateAreaMaster")]
        public ActionResult<AreaMasterResponse> Put([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/Area/UpdateAreaMaster";
                //AreaMasterResponse response = generalUtility.InvokePostHttpClient<AreaMasterResponse, AreaMasterRequest>(areaMasterRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("DeleteAreaManager")]
        public ActionResult<AreaMasterResponse> Patch([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/Area/DeleteAreaManager";
                //AreaMasterResponse response = generalUtility.InvokePostHttpClient<AreaMasterResponse, AreaMasterRequest>(areaMasterRequest, Uri);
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
