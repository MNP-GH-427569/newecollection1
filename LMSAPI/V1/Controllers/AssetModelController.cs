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
    [Route("api/v1/AssetModels")]
    public class AssetModelController : Controller
    {
        [HttpGet("getAssetModels")]
        public ActionResult<AssetModelResponse> Get([FromQuery]GeneralRequest generalRequest, int flag)
        {
            if (ModelState.IsValid)
            {
                AssetModelManager assetModelManager = new AssetModelManager();
                return Ok(assetModelManager.GetAssetModels(generalRequest, flag));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getAssetModelData")]
        public ActionResult<AssetModelResponse> Get([FromQuery]GeneralRequest generalRequest, int manufacturer_Id, int asset_Category_id, int flag)
        {
            if (ModelState.IsValid)
            {
                AssetModelManager assetModelManager = new AssetModelManager();
                return Ok(assetModelManager.GetAssetModelData(generalRequest, manufacturer_Id, asset_Category_id, flag));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getAssetModelBranchData")]
        public ActionResult<AssetModelResponse> Get(int assetModelID, [FromQuery]FirmRequest firmRequest)
        {
            if (ModelState.IsValid)
            {
                AssetModelManager assetModelManager = new AssetModelManager();
                return Ok(assetModelManager.GetAssetModelBranchData(assetModelID, firmRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPost("GetAssetModelsDealerData")]
        public ActionResult<AssetModelResponse> GetDealerData([FromBody]GetAssetModelsDealerRequest request)
        {
            if (ModelState.IsValid)
            {
                AssetModelManager assetModelManager = new AssetModelManager();
                return Ok(assetModelManager.GetAssetModelsDealerData(request));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }


        [HttpGet("getBranchDealerDtls")]
        public ActionResult<DealerResponse> Get([FromQuery]GeneralRequest _generalRequest, int dealerType, int branchID)
        {
            if (ModelState.IsValid)
            {
                AssetModelManager assetModelManager = new AssetModelManager();
                return Ok(assetModelManager.GetBranchDealerDtls(_generalRequest, dealerType, branchID));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getAssetModelDetails")]
        public ActionResult<AssetModelResponse> Get(int assetModelID, int branchID, int dealerID, int manufacturingyear, [FromQuery]FirmRequest firmRequest)
        {
            if (ModelState.IsValid)
            {
                AssetModelManager assetModelManager = new AssetModelManager();
                return Ok(assetModelManager.GetAssetModelDetails(assetModelID, branchID, dealerID, manufacturingyear, firmRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getAssetModelBranchDetails")]
        public ActionResult<AssetModelResponse> Get(int assetModelID, int type, int branchID, [FromQuery]FirmRequest firmRequest)
        {
            if (ModelState.IsValid)
            {
                AssetModelManager assetModelManager = new AssetModelManager();
                return Ok(assetModelManager.GetAssetModelBranchDetails(assetModelID, type, branchID, firmRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpGet("getAssetModelBranchDtl")]
        public ActionResult<AssetModelResponse> Get(int assetModelID, int branchID, [FromQuery]FirmRequest firmRequest)
        {
            if (ModelState.IsValid)
            {
                AssetModelManager assetModelManager = new AssetModelManager();
                return Ok(assetModelManager.GetAssetModelBranchDtl(assetModelID, branchID, firmRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpGet("getDepreciation")]
        public ActionResult<DepreciationResponse> Get([FromQuery]DepreciationRequest _depreciationRequest)
        {
            if (ModelState.IsValid)
            {
                AssetModelManager assetModelManager = new AssetModelManager();
                return Ok(assetModelManager.GetDepreciation(_depreciationRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getManufacturingYear")]
        public ActionResult<AssetModelResponse> Get([FromQuery]FirmRequest _firmRequest)
        {
            if (ModelState.IsValid)
            {
                AssetModelManager assetModelManager = new AssetModelManager();
                return Ok(assetModelManager.GetManufacturingYear(_firmRequest));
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
                AssetModelManager assetModelManager = new AssetModelManager();
                return Ok(assetModelManager.AddAssetModels(assetModelRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("UpdateAssetModels")]
        public ActionResult<AssetModelResponse> Put([FromBody]AssetModelRequest assetModelRequest)
        {
            if (ModelState.IsValid)
            {
                AssetModelManager assetModelManager = new AssetModelManager();
                return Ok(assetModelManager.UpdateAssetModels(assetModelRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("DeleteAssetModels")]
        public ActionResult<AssetModelResponse> Patch([FromBody]AssetModelRequest assetModelRequest)
        {
            if (ModelState.IsValid)
            {
                AssetModelManager assetModelManager = new AssetModelManager();
                return Ok(assetModelManager.DeleteAssetModels(assetModelRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        //[HttpPost("getApprovalAssetModels")]
        //public ActionResult<ApprovalAssetResponse> Post([FromBody]GeneralRequest generalRequest)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        AssetModelManager assetModelManager = new AssetModelManager();
        //        return Ok(assetModelManager.GetApprovedAssetModelsList(generalRequest));
        //    }
        //    else
        //    {
        //        return BadRequest(ModelState);
        //    }
        //}

        //[HttpGet("GetAssetImage")]
        //public ActionResult<AssetDocumentResponse> GetDocument(int documentNo)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        AssetModelManager assetModelManager = new AssetModelManager();
        //        AssetDocumentResponse applicationDocumentsResponse = assetModelManager.GetDocument(documentNo);
        //        return Ok(applicationDocumentsResponse);
        //    }
        //    else
        //    {
        //        return BadRequest(ModelState);
        //    }
        //}

        //[HttpPost("ApproveAssetModels")]
        //public ActionResult<AssetModelResponse> Post([FromBody]AssetModelApproveRequest assetModelRequest)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        AssetModelManager assetModelManager = new AssetModelManager();
        //        return Ok(assetModelManager.AssetModelApproval(assetModelRequest));
        //    }
        //    else
        //    {
        //        return BadRequest(ModelState);
        //    }
        //}
    }


}
