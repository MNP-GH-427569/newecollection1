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
    [Route("api/v1/ZipCode")]
    [ApiController]
    public class ZipCodeController : Controller
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();
        EncryptedResponse nwresponse = new EncryptedResponse();
        [HttpGet("getZipCodeDetails")]
        public ActionResult<ZipCodeResponse> Get(string flag,string districtID)
        {
            if (ModelState.IsValid)
            {

                string flag1 = generalUtility.DecryptPassword(flag);
                string districtID1 = generalUtility.DecryptPassword(districtID);


                string Uri = appConfiguration.BaseUrlGen + "v1/ZipCode/getZipCodeDetails?flag=" + Convert.ToInt32(flag1) + "&districtID=" + Convert.ToInt32(districtID1) + "";
                //ZipCodeResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<ZipCodeResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getZipCodeData")]
        public ActionResult<ZipCodeResponse> Get(string zipcode)
        {
            if (ModelState.IsValid)
            {

                string zipcode1 = generalUtility.DecryptPassword(zipcode);


                string Uri = appConfiguration.BaseUrlGen + "v1/ZipCode/getZipCodeData?zipcode=" + Convert.ToInt32(zipcode1) + "";
                //ZipCodeResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<ZipCodeResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost]
        public ActionResult<ZipCodeResponse> Post([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/ZipCode";
                //ZipCodeResponse response = generalUtility.InvokePostHttpClient<ZipCodeResponse, ZipCodeRequest>(zipCodeRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("UpdateZipCode")]
        public ActionResult<ZipCodeResponse> Put([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/ZipCode/UpdateZipCode";
                //ZipCodeResponse response = generalUtility.InvokePostHttpClient<ZipCodeResponse, ZipCodeRequest>(zipCodeRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("DeleteZipCode")]
        public ActionResult<ZipCodeResponse> Patch([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/ZipCode/DeleteZipCode";
                //ZipCodeResponse response = generalUtility.InvokePostHttpClient<ZipCodeResponse, ZipCodeRequest>(zipCodeRequest, Uri);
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
