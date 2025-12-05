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
    [Route("api/v1/Area")]
    public class AreaController : Controller
    {
        [HttpGet("getArea")]
        public ActionResult<AreaMasterResponse> Get(int flag, GeneralRequest generalRequest)
        {
            if (ModelState.IsValid)
            {
                AreaManager areaManager = new AreaManager();
                return Ok(areaManager.GetAreaData(generalRequest, flag));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getAreaDetails")]
        public ActionResult<AreaMasterResponse> Get(int areaID)
        {
            if (ModelState.IsValid)
            {
                AreaManager areaManager = new AreaManager();
                return Ok(areaManager.GetAreaDetails(areaID));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPost("AreaMaster")]
        public ActionResult<AreaMasterResponse> Post([FromBody]AreaMasterRequest areaMasterRequest)
        {
            if (ModelState.IsValid)
            {
                AreaManager areaManager = new AreaManager();
                return Ok(areaManager.AddArea(areaMasterRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("UpdateAreaMaster")]
        public ActionResult<AreaMasterResponse> Put([FromBody]AreaMasterRequest areaMasterRequest)
        {
            if (ModelState.IsValid)
            {
                AreaManager areaManager = new AreaManager();
                return Ok(areaManager.UpdateArea(areaMasterRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("DeleteAreaManager")]
        public ActionResult<AreaMasterResponse> Patch([FromBody]AreaMasterRequest areaMasterRequest)
        {
            if (ModelState.IsValid)
            {
                AreaManager areaManager = new AreaManager();
                return Ok(areaManager.DeleteArea(areaMasterRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }


}
