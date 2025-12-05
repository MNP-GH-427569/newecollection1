using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using LMSAPIGen.V1.Models.Request;
using LMSAPIGen.V1.Models.Response;
using LMSAPIGen.V1.Utilities;
using System;

namespace LMSAPIGen.V1.Controllers
{
    [TokenValidator]
    [Produces("application/json")]
    [Route("api/v1/Region")]
    public class RegionController : Controller
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();
        EncryptedResponse nwresponse = new EncryptedResponse();
        [HttpGet("getRegions")]
        public ActionResult<RegionMasterResponse> Get(string flag, [FromQuery]GeneralRequest generalRequest)
        {
            if (ModelState.IsValid)
            {
                string flag1 = generalUtility.DecryptPassword(flag);
                string firmid = generalUtility.DecryptPassword(generalRequest.FIRM_ID);
                string productid = generalUtility.DecryptPassword(generalRequest.PRODUCT_ID);
                int flag2 = Convert.ToInt32(flag1);
                int firmid1 = Convert.ToInt32(firmid);
                int productid1 = Convert.ToInt32(productid);
                string Uri = appConfiguration.BaseUrlGen + "v1/Region/getRegions?flag=" + flag2 + "&FIRM_ID=" + firmid1 + "&PRODUCT_ID=" + productid1 + "";
                //RegionMasterResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<RegionMasterResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getRegionDetails")]
        public ActionResult<RegionMasterResponse> Get(string regionID)
        {
            if (ModelState.IsValid)
            {
                string regionID1 = generalUtility.DecryptPassword(regionID);
                int regionID2 = Convert.ToInt32(regionID1);
                string Uri = appConfiguration.BaseUrlGen + "v1/Region/getRegionDetails?regionID=" + regionID2 + "";
                //RegionMasterResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<RegionMasterResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
       
        [HttpPost]
        public ActionResult<RegionMasterResponse> Post([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/Region";
                //RegionMasterResponse response = generalUtility.InvokePostHttpClient<RegionMasterResponse, RegionMasterRequest>(regionMasterRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("UpdateRegion")]
        public ActionResult<RegionMasterResponse> Put([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/Region/UpdateRegion";
                //RegionMasterResponse response = generalUtility.InvokePostHttpClient<RegionMasterResponse, RegionMasterRequest>(regionMasterRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("DeleteRegion")]
        public ActionResult<RegionMasterResponse> Patch([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/Region/DeleteRegion";
                //RegionMasterResponse response = generalUtility.InvokePostHttpClient<RegionMasterResponse, RegionMasterRequest>(regionMasterRequest, Uri);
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
