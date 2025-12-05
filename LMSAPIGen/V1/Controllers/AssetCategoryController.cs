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
    [Route("api/v1/AssetCategory")]
    [ApiController]
    public class AssetCategoryController : Controller
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();
        [HttpGet("getAssetCategory")]
        public ActionResult<AssetCategoryResponse> Get(string flag, [FromQuery]GeneralRequest generalRequest)
        {
            EncryptedResponse nwresponse = new EncryptedResponse();
            if (ModelState.IsValid)
            {
                string flag1 = generalUtility.DecryptPassword(flag);
                string firmid = generalUtility.DecryptPassword(generalRequest.FIRM_ID);
                string productid = generalUtility.DecryptPassword(generalRequest.PRODUCT_ID);
                string Uri = appConfiguration.BaseUrlGen + "v1/AssetCategory/getAssetCategory?flag=" + Convert.ToInt32(flag1) + "&FIRM_ID=" + Convert.ToInt32(firmid) + "&PRODUCT_ID=" + Convert.ToInt32(productid) + "";
                //AssetCategoryResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<AssetCategoryResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getAssetCategories")]
        public ActionResult<AssetCategoryResponse> Get([FromQuery]GeneralRequest generalRequest, string manufacturerID)
        {
            EncryptedResponse nwresponse = new EncryptedResponse();
            if (ModelState.IsValid)
            {
                string manufacturerID1 = generalUtility.DecryptPassword(manufacturerID);
                string firmid = generalUtility.DecryptPassword(generalRequest.FIRM_ID);
                string productid = generalUtility.DecryptPassword(generalRequest.PRODUCT_ID);
                string Uri = appConfiguration.BaseUrlGen + "v1/AssetCategory/getAssetCategories?FIRM_ID=" + Convert.ToInt32(firmid) + "&PRODUCT_ID=" + Convert.ToInt32(productid) + "&manufacturerID=" + Convert.ToInt32(manufacturerID1) + "";
                //AssetCategoryResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<AssetCategoryResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getProductAssetCategories")]
        public ActionResult<AssetCategoryResponse> Get([FromQuery]GeneralRequest generalRequest)
        {
            EncryptedResponse nwresponse = new EncryptedResponse();
            if (ModelState.IsValid)
            {
                string firmid = generalUtility.DecryptPassword(generalRequest.FIRM_ID);
                string productid = generalUtility.DecryptPassword(generalRequest.PRODUCT_ID);
                string Uri = appConfiguration.BaseUrlGen + "v1/AssetCategory/getProductAssetCategories?FIRM_ID=" + Convert.ToInt32(firmid) + "&PRODUCT_ID=" + Convert.ToInt32(productid) + "";
                //AssetCategoryResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<AssetCategoryResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost]
        public ActionResult<AssetCategoryResponse> Post([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/AssetCategory";
                //AssetCategoryResponse response = generalUtility.InvokePostHttpClient<AssetCategoryResponse, AssetCategoryRequest>(assetCategoryRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("UpdateAssetCategory")]
        public ActionResult<AssetCategoryResponse> Put([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/AssetCategory/UpdateAssetCategory";
                //AssetCategoryResponse response = generalUtility.InvokePostHttpClient<AssetCategoryResponse, AssetCategoryRequest>(assetCategoryRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("DeleteAssetCategory")]
        public ActionResult<AssetCategoryResponse> Patch([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/AssetCategory/DeleteAssetCategory";
                //AssetCategoryResponse response = generalUtility.InvokePostHttpClient<AssetCategoryResponse, AssetCategoryRequest>(assetCategoryRequest, Uri);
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
