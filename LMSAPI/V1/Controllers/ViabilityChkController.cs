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
    [Route("api/v1/ViabilityChk")]
    public class ViabilityChkController : Controller
    {
        [HttpGet("getFleetDetails")]
        public ActionResult<ViabilityChkResponse> Get(GeneralRequest generalRequest, int applicationID)
        {
            if (ModelState.IsValid)
            {
                ViabilityChkManager viabilityChkManager = new ViabilityChkManager();
                return Ok(viabilityChkManager.GetViabilityChkDetailsData(generalRequest, applicationID));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost]
        public ActionResult<ViabilityChkResponse> Post([FromBody]ViabilityChkRequest viabilityChkRequest)
        {
            if (ModelState.IsValid)
            {
                ViabilityChkManager viabilityChkManager = new ViabilityChkManager();
                return Ok(viabilityChkManager.InserViabilityChkDetailsData(viabilityChkRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }


}
