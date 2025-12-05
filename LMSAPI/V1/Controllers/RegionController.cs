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
    [Route("api/v1/Region")]
    public class RegionController : Controller
    {
        [HttpGet("getRegions")]
        public ActionResult<RegionMasterResponse> Get(int flag, GeneralRequest generalRequest)
        {
            if (ModelState.IsValid)
            {
                RegionManager regionManager = new RegionManager();
                return Ok(regionManager.GetRegionData(generalRequest, flag));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getRegionDetails")]
        public ActionResult<RegionMasterResponse> Get(int regionID)
        {
            if (ModelState.IsValid)
            {
                RegionManager regionManager = new RegionManager();
                return Ok(regionManager.GetRegionDetails(regionID));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPost]
        public ActionResult<RegionMasterResponse> Post([FromBody]RegionMasterRequest regionMasterRequest)
        {
            if (ModelState.IsValid)
            {
                RegionManager regionManager = new RegionManager();
                return Ok(regionManager.AddRegions(regionMasterRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("UpdateRegion")]
        public ActionResult<RegionMasterResponse> Put([FromBody]RegionMasterRequest regionMasterRequest)
        {
            if (ModelState.IsValid)
            {
                RegionManager regionManager = new RegionManager();
                return Ok(regionManager.UpdateRegions(regionMasterRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("DeleteRegion")]
        public ActionResult<RegionMasterResponse> Patch([FromBody]RegionMasterRequest regionMasterRequest)
        {
            if (ModelState.IsValid)
            {
                RegionManager regionManager = new RegionManager();
                return Ok(regionManager.DeleteRegions(regionMasterRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }


}
