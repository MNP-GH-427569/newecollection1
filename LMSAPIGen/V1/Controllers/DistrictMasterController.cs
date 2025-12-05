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
    [Route("api/v1/District")]
    [ApiController]
    public class DistrictMasterController : Controller
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();
        EncryptedResponse nwresponse = new EncryptedResponse();
        [HttpGet]
        public ActionResult<DistrictMasterResponse> Get(string flag, string stateID)
        {
            if (ModelState.IsValid)
            {
                string flag1 = generalUtility.DecryptPassword(flag);
                string stateID1 = generalUtility.DecryptPassword(stateID);
                int flag2 = Convert.ToInt32(flag1);
                int stateID2 = Convert.ToInt32(stateID1);
                string Uri = appConfiguration.BaseUrlGen + "v1/District?flag=" + flag2 + "&stateID=" + stateID2+ "";
                //DistrictMasterResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<DistrictMasterResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost]
        public ActionResult<DistrictMasterResponse> Post([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/District";
                //DistrictMasterResponse response = generalUtility.InvokePostHttpClient<DistrictMasterResponse, DistrictMasterRequest>(districtMasterRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("UpdateDistrict")]
        public ActionResult<DistrictMasterResponse> Put([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/District/UpdateDistrict";
                //DistrictMasterResponse response = generalUtility.InvokePostHttpClient<DistrictMasterResponse, DistrictMasterRequest>(districtMasterRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("DeleteDistrict")]
        public ActionResult<DistrictMasterResponse> Patch([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/District/DeleteDistrict";
                //DistrictMasterResponse response = generalUtility.InvokePostHttpClient<DistrictMasterResponse, DistrictMasterRequest>(districtMasterRequest, Uri);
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

