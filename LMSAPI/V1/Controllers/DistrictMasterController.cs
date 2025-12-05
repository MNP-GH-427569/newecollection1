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
    [Route("api/v1/District")]
    public class DistrictMasterController : Controller
    {
        [HttpGet]
        public ActionResult<DistrictMasterResponse> Get(int flag, int stateID)
        {
            if (ModelState.IsValid)
            {
                DistrictMasterManager districtMasterManager = new DistrictMasterManager();
                return Ok(districtMasterManager.GetDistrictDetails(flag, stateID));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost]
        public ActionResult<DistrictMasterResponse> Post([FromBody]DistrictMasterRequest districtMasterRequest)
        {
            if (ModelState.IsValid)
            {
                DistrictMasterManager districtMasterManager = new DistrictMasterManager();
                return Ok(districtMasterManager.AddDistricts(districtMasterRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("UpdateDistrict")]
        public ActionResult<DistrictMasterResponse> Put([FromBody]DistrictMasterRequest districtMasterRequest)
        {
            if (ModelState.IsValid)
            {
                DistrictMasterManager districtMasterManager = new DistrictMasterManager();
                return Ok(districtMasterManager.UpdateDistricts(districtMasterRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("DeleteDistrict")]
        public ActionResult<DistrictMasterResponse> Patch([FromBody]DistrictMasterRequest districtMasterRequest)
        {
            if (ModelState.IsValid)
            {
                DistrictMasterManager districtMasterManager = new DistrictMasterManager();
                return Ok(districtMasterManager.DeleteDistricts(districtMasterRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}
