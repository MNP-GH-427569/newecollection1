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
    [Route("api/v1/SubIndustries")]
    public class SubIndustryController : Controller
    {
        [HttpGet]
        public ActionResult<SubIndustryResponse> Get([FromQuery]FirmRequest firmRequest, int flag)
        {
            if (ModelState.IsValid)
            {
                SubIndustryManager subIndustryManager = new SubIndustryManager();
                return Ok(subIndustryManager.GetSubIndustryDetails(firmRequest, flag));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost]
        public ActionResult<SubIndustryResponse> Post([FromBody]SubIndustryRequest subindustryRequest)
        {
            if (ModelState.IsValid)
            {
                SubIndustryManager subIndustryManager = new SubIndustryManager();
                return Ok(subIndustryManager.AddSubIndustryData(subindustryRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("UpdateSubIndustries")]
        public ActionResult<IndustryResponse> Put([FromBody]SubIndustryRequest subindustryRequest)
        {
            if (ModelState.IsValid)
            {
                SubIndustryManager subIndustryManager = new SubIndustryManager();
                return Ok(subIndustryManager.UpdateSubIndustryData(subindustryRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("DeleteSubIndustries")]
        public ActionResult<IndustryResponse> Patch([FromBody]SubIndustryRequest subindustryRequest)
        {
            if (ModelState.IsValid)
            {
                SubIndustryManager subIndustryManager = new SubIndustryManager();
                return Ok(subIndustryManager.DeleteSubIndustryData(subindustryRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}
