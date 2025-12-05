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
    // [Route("api/v1/[controller]")] 
    [Route("api/v1/AssetModels")]
    [ApiController]
    public class AssetModelController : Controller
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();
        [HttpGet("getAssetModels")]
        public ActionResult<AssetModelResponse> Get([FromQuery]GeneralRequest generalRequest, string flag)
        {
            EncryptedResponse nwresponse = new EncryptedResponse();
            if (ModelState.IsValid)
            {
                string flag1 = generalUtility.DecryptPassword(flag);
                string firmid = generalUtility.DecryptPassword(generalRequest.FIRM_ID);
                string productid = generalUtility.DecryptPassword(generalRequest.PRODUCT_ID);
                string Uri = appConfiguration.BaseUrlGen + "v1/AssetModels/getAssetModels?FIRM_ID=" + Convert.ToInt32(firmid) + "&PRODUCT_ID=" + Convert.ToInt32(productid) + "&flag=" + Convert.ToInt32(flag1) + "";
                //AssetModelResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<AssetModelResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);

                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getAssetModelData")]
        public ActionResult<AssetModelResponse> Get([FromQuery]GeneralRequest generalRequest, string manufacturer_Id, string asset_Category_id, string flag)
        {
            EncryptedResponse nwresponse = new EncryptedResponse();
            if (ModelState.IsValid)
            {
                string flag1 = generalUtility.DecryptPassword(flag);
                string manufacturer_Id1 = generalUtility.DecryptPassword(manufacturer_Id);
                string asset_Category_id1 = generalUtility.DecryptPassword(asset_Category_id);
                string firmid = generalUtility.DecryptPassword(generalRequest.FIRM_ID);
                string productid = generalUtility.DecryptPassword(generalRequest.PRODUCT_ID);
                string Uri = appConfiguration.BaseUrlGen + "v1/AssetModels/getAssetModelData?FIRM_ID=" + Convert.ToInt32(firmid) + "&PRODUCT_ID=" + Convert.ToInt32(productid) + "&manufacturer_Id=" + Convert.ToInt32(manufacturer_Id1) + "&asset_Category_id=" + Convert.ToInt32(asset_Category_id1) + "&flag=" + Convert.ToInt32(flag1) + "";
                //AssetModelResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<AssetModelResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getAssetModelBranchData")]
        public ActionResult<AssetModelResponse> Get(string assetModelID, [FromQuery]FirmRequest firmRequest)
        {
            EncryptedResponse nwresponse = new EncryptedResponse();
            if (ModelState.IsValid)
            {
                string assetModelID1 = generalUtility.DecryptPassword(assetModelID);
                string firmid = generalUtility.DecryptPassword(firmRequest.FIRM_ID);
                string Uri = appConfiguration.BaseUrlGen + "v1/AssetModels/getAssetModelBranchData?assetModelID=" + Convert.ToInt32(assetModelID1) + "&FIRM_ID=" + Convert.ToInt32(firmid) + "";
                //AssetModelResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<AssetModelResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("GetAssetModelsDealerData")]
        public ActionResult<AssetModelResponse> GetDealerData([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/AssetModels/GetAssetModelsDealerData";
                //AssetModelResponse response = generalUtility.InvokePostHttpClient<AssetModelResponse, GetAssetModelsDealerRequest>(request, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getBranchDealerDtls")]
        public ActionResult<DealerResponse> Get([FromQuery]GeneralRequest _generalRequest, string dealerType, string branchID)
        {
            EncryptedResponse nwresponse = new EncryptedResponse();
            if (ModelState.IsValid)
            {
                string dealerType1 = generalUtility.DecryptPassword(dealerType);
                string branchID1 = generalUtility.DecryptPassword(branchID);
                string firmid = generalUtility.DecryptPassword(_generalRequest.FIRM_ID);
                string productid = generalUtility.DecryptPassword(_generalRequest.PRODUCT_ID);
                string Uri = appConfiguration.BaseUrlGen + "v1/AssetModels/getBranchDealerDtls?FIRM_ID=" + Convert.ToInt32(firmid) + "&PRODUCT_ID=" + Convert.ToInt32(productid) + "&dealerType=" + Convert.ToInt32(dealerType1) + "&branchID=" + Convert.ToInt32(branchID1) + "";
                //DealerResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<DealerResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getAssetModelDetails")]
        public ActionResult<AssetModelResponse> Get(string assetModelID, string branchID, string dealerID, string manufacturingyear, [FromQuery]FirmRequest firmRequest)
        {
            EncryptedResponse nwresponse = new EncryptedResponse();
            if (ModelState.IsValid)
            {
                string assetModelID1 = generalUtility.DecryptPassword(assetModelID);
                string branchID1 = generalUtility.DecryptPassword(branchID);
                string dealerID1 = generalUtility.DecryptPassword(dealerID);
                string manufacturingyear1 = generalUtility.DecryptPassword(manufacturingyear);
                string firmid = generalUtility.DecryptPassword(firmRequest.FIRM_ID); 
                string Uri = appConfiguration.BaseUrlGen + "v1/AssetModels/getAssetModelDetails?assetModelID=" + Convert.ToInt32(assetModelID1) + "&branchID=" + Convert.ToInt32(branchID1) + "&dealerID=" + Convert.ToInt32(dealerID1) + "&manufacturingyear=" + Convert.ToInt32(manufacturingyear1) + "&FIRM_ID=" + Convert.ToInt32(firmid) + "";
                //AssetModelResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<AssetModelResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getAssetModelBranchDetails")]
        public ActionResult<AssetModelResponse> Get(string assetModelID, string type, string branchID, [FromQuery]FirmRequest firmRequest)
        {
            EncryptedResponse nwresponse = new EncryptedResponse();
            if (ModelState.IsValid)
            {
                string assetModelID1 = generalUtility.DecryptPassword(assetModelID);
                string branchID1 = generalUtility.DecryptPassword(branchID);
                string type1 = generalUtility.DecryptPassword(type);
                string firmid = generalUtility.DecryptPassword(firmRequest.FIRM_ID);
                string Uri = appConfiguration.BaseUrlGen + "v1/AssetModels/getAssetModelBranchDetails?assetModelID=" + Convert.ToInt32(assetModelID1) + "&type=" + Convert.ToInt32(type1) + "&branchID=" + Convert.ToInt32(branchID1) + "&FIRM_ID=" + Convert.ToInt32(firmid) + "";
                //AssetModelResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<AssetModelResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getAssetModelBranchDtl")]
        public ActionResult<AssetModelResponse> Get(string assetModelID, string branchID, [FromQuery]FirmRequest firmRequest)
        {
            EncryptedResponse nwresponse = new EncryptedResponse();
            if (ModelState.IsValid)
            {
                string assetModelID1 = generalUtility.DecryptPassword(assetModelID);
                string branchID1 = generalUtility.DecryptPassword(branchID);
                string firmid = generalUtility.DecryptPassword(firmRequest.FIRM_ID);
                string Uri = appConfiguration.BaseUrlGen + "v1/AssetModels/getAssetModelBranchDtl?assetModelID=" + Convert.ToInt32(assetModelID1) + "&branchID=" + Convert.ToInt32(branchID1) + "&FIRM_ID=" + Convert.ToInt32(firmid) + "";
                //AssetModelResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<AssetModelResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }


        [HttpGet("getDepreciation")]
        public ActionResult<DepreciationResponse> Get([FromQuery]DepreciationRequest _depreciationRequest)
        {
            EncryptedResponse nwresponse = new EncryptedResponse();
            if (ModelState.IsValid)
            {               
                string firmid = generalUtility.DecryptPassword(_depreciationRequest.FIRM_ID);
                string assetmodelId = generalUtility.DecryptPassword(_depreciationRequest.ASSET_MODEL_ID);
                string depreciationper = generalUtility.DecryptPassword(_depreciationRequest.DEPRECIATION_PER);
                string year = generalUtility.DecryptPassword(_depreciationRequest.YEAR);
                string manufacturingYear = generalUtility.DecryptPassword(_depreciationRequest.MANUFACTURING_YEAR);
                string Uri = appConfiguration.BaseUrlGen + "v1/AssetModels/getDepreciation?FIRM_ID=" + Convert.ToInt32(firmid) + "&ASSET_MODEL_ID=" + Convert.ToInt32(assetmodelId) + "&DEPRECIATION_PER=" + Convert.ToDecimal(depreciationper) + "&YEAR=" + Convert.ToInt32(year) + "&MANUFACTURING_YEAR=" + Convert.ToInt32(manufacturingYear) + "";
                //DepreciationResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<DepreciationResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getManufacturingYear")]
        public ActionResult<AssetModelResponse> Get([FromQuery]FirmRequest _firmRequest)
        {
            EncryptedResponse nwresponse = new EncryptedResponse();
            if (ModelState.IsValid)
            {
                string firmid = generalUtility.DecryptPassword(_firmRequest.FIRM_ID);
                string Uri = appConfiguration.BaseUrlGen + "v1/AssetModels/getManufacturingYear?FIRM_ID=" + Convert.ToInt32(firmid) + "";
                //AssetModelResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<AssetModelResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost]
        public ActionResult<AssetModelResponse> Post([FromBody]AssetModelRequest assetModelRequest)
        {
            if (ModelState.IsValid)
            {
                string Uri = appConfiguration.BaseUrlGen + "v1/AssetModels";
                AssetModelResponse response = generalUtility.InvokePostHttpClient<AssetModelResponse, AssetModelRequest>(assetModelRequest, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("UpdateAssetModels")]
        public ActionResult<AssetModelResponse> Put([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/AssetModels/UpdateAssetModels";
                //AssetModelResponse response = generalUtility.InvokePostHttpClient<AssetModelResponse, AssetModelRequest>(assetModelRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("DeleteAssetModels")]
        public ActionResult<AssetModelResponse> Patch([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/AssetModels/DeleteAssetModels";
                //AssetModelResponse response = generalUtility.InvokePostHttpClient<AssetModelResponse, AssetModelRequest>(assetModelRequest, Uri);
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
