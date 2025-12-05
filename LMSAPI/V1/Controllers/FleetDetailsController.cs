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
    [Route("api/v1/FleetDetails")]
    public class FleetDetailsController : Controller
    {
        [HttpGet("getFleetDetails")]
        public ActionResult<FleetDetailsResponse> Get(GeneralRequest generalRequest, int applicationID)
        {
            if (ModelState.IsValid)
            {
                FleetDetailsManager fleetDetailsManager = new FleetDetailsManager();
                return Ok(fleetDetailsManager.GetFleetDetailsData(generalRequest, applicationID));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost]
        public ActionResult<FleetDetailsResponse> Post([FromBody]FleetDetailsRequest fleetDetailsRequest)
        {
            if (ModelState.IsValid)
            {
                FleetDetailsManager fleetDetailsManager = new FleetDetailsManager();
                return Ok(fleetDetailsManager.InserFleetDetailsData(fleetDetailsRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }


}
