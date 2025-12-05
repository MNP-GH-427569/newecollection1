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
    [Route("api/v1/Manufacturers")]
    [ApiController]
    public class ManufacturerController : Controller
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();
        EncryptedResponse nwresponse = new EncryptedResponse();
        [HttpGet("getManufacturers")]
        public ActionResult<ManufacturerResponse> Get(string flag, [FromQuery]GeneralRequest generalRequest)
        {
            if (ModelState.IsValid)
            {
                string flag1 = generalUtility.DecryptPassword(flag);
                string firmid = generalUtility.DecryptPassword(generalRequest.FIRM_ID);
                string productid = generalUtility.DecryptPassword(generalRequest.PRODUCT_ID);
                int flag2 = Convert.ToInt32(flag1);
                int firmid1 = Convert.ToInt32(firmid);
                int productid1 = Convert.ToInt32(productid);
                string Uri = appConfiguration.BaseUrlGen + "v1/Manufacturers/getManufacturers?flag=" + flag2 + "&FIRM_ID=" + firmid1 + "&PRODUCT_ID=" + productid1 + "";
                //ManufacturerResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<ManufacturerResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getManufacturersByAssetCat")]
        public ActionResult<ManufacturerResponse> GetMF(string flag, [FromQuery]GeneralRequest generalRequest, string assetCategoryId)
        {
            if (ModelState.IsValid)
            {
                string flag1 = generalUtility.DecryptPassword(flag);
                string firmid = generalUtility.DecryptPassword(generalRequest.FIRM_ID);
                string productid = generalUtility.DecryptPassword(generalRequest.PRODUCT_ID);
                string assetCategoryId1 = generalUtility.DecryptPassword(assetCategoryId);
                int flag2 = Convert.ToInt32(flag1);
                int firmid1 = Convert.ToInt32(firmid);
                int productid1 = Convert.ToInt32(productid);
                int assetCategoryId2 = Convert.ToInt32(assetCategoryId1);
                string Uri = appConfiguration.BaseUrlGen + "v1/Manufacturers/getManufacturersByAssetCat?flag=" + flag2 + "&FIRM_ID=" + firmid1 + "&PRODUCT_ID=" + productid1 + "&assetCategoryId="+ assetCategoryId2 + "";
                //ManufacturerResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<ManufacturerResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost]
        public ActionResult<ManufacturerResponse> Post([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/Manufacturers";
                //ManufacturerResponse response = generalUtility.InvokePostHttpClient<ManufacturerResponse, ManufacturerRequest>(manufacturerRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("UpdateManufacturers")]
        public ActionResult<ManufacturerResponse> Put([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/Manufacturers/UpdateManufacturers";
                //ManufacturerResponse response = generalUtility.InvokePostHttpClient<ManufacturerResponse, ManufacturerRequest>(manufacturerRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("DeleteManufacturers")]
        public ActionResult<ManufacturerResponse> Patch([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/Manufacturers/DeleteManufacturers";
                //ManufacturerResponse response = generalUtility.InvokePostHttpClient<ManufacturerResponse, ManufacturerRequest>(manufacturerRequest, Uri);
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
