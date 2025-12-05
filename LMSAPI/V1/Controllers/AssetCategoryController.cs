using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using LMSAPI.V1.BLL;
using LMSAPI.V1.Models.Response;
using LMSAPI.V1.Models.Properties;
using LMSAPI.V1.Models.Request;

namespace LMSAPI.V1.Controllers
{

    [Produces("application/json")]
    [Route("api/v1/AssetCategory")]
    public class AssetCategoryController : Controller
    {
        [HttpGet("getAssetCategory")]
        public ActionResult<AssetCategoryResponse> Get(int flag, [FromQuery]GeneralRequest generalRequest)
        {
            if (ModelState.IsValid)
            {
                AssetCategoryManager assetCategoryManager = new AssetCategoryManager();
                return Ok(assetCategoryManager.GetAssetCategoryData(generalRequest, flag));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getAssetCategories")]
        public ActionResult<AssetCategoryResponse> Get([FromQuery]GeneralRequest generalRequest, int manufacturerID)
        {
            if (ModelState.IsValid)
            {
                AssetCategoryManager assetCategoryManager = new AssetCategoryManager();
                return Ok(assetCategoryManager.GetAssetCategories(generalRequest, manufacturerID));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getProductAssetCategories")]
        public ActionResult<AssetCategoryResponse> Get([FromQuery]GeneralRequest generalRequest)
        {
            if (ModelState.IsValid)
            {
                AssetCategoryManager assetCategoryManager = new AssetCategoryManager();
                return Ok(assetCategoryManager.GetProductAssetCategories(generalRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost]
        public ActionResult<AssetCategoryResponse> Post([FromBody]AssetCategoryRequest assetCategoryRequest)
        {
            if (ModelState.IsValid)
            {
                AssetCategoryManager assetCategoryManager = new AssetCategoryManager();
                return Ok(assetCategoryManager.AddAssetCategory(assetCategoryRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("UpdateAssetCategory")]
        public ActionResult<AssetCategoryResponse> Put([FromBody]AssetCategoryRequest assetCategoryRequest)
        {
            if (ModelState.IsValid)
            {
                AssetCategoryManager assetCategoryManager = new AssetCategoryManager();
                return Ok(assetCategoryManager.UpdateAssetCategory(assetCategoryRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("DeleteAssetCategory")]
        public ActionResult<AssetCategoryResponse> Patch([FromBody]AssetCategoryRequest assetCategoryRequest)
        {
            if (ModelState.IsValid)
            {
                AssetCategoryManager assetCategoryManager = new AssetCategoryManager();
                return Ok(assetCategoryManager.DeleteAssetCategory(assetCategoryRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }


}
