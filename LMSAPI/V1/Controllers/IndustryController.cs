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
    [Route("api/v1/Industries")]
    public class IndustryController : Controller
    {
        [HttpGet]
        public ActionResult<IndustryResponse> Get([FromQuery]FirmRequest firmRequest, int flag)
        {
            if (ModelState.IsValid)
            {
                IndustryManager industryManager = new IndustryManager();
                return Ok(industryManager.GetIndustryDetails(firmRequest, flag));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost]
        public ActionResult<IndustryResponse> Post([FromBody]IndustryRequest industryRequest)
        {
            if (ModelState.IsValid)
            {
                IndustryManager industryManager = new IndustryManager();
                return Ok(industryManager.AddIndustryData(industryRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("UpdateIndustries")]
        public ActionResult<IndustryResponse> Put([FromBody]IndustryRequest industryRequest)
        {
            if (ModelState.IsValid)
            {
                IndustryManager industryManager = new IndustryManager();
                return Ok(industryManager.UpdateIndustryData(industryRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("DeleteIndustries")]
        public ActionResult<IndustryResponse> Patch([FromBody]IndustryRequest industryRequest)
        {
            if (ModelState.IsValid)
            {
                IndustryManager industryManager = new IndustryManager();
                return Ok(industryManager.DeleteIndustryData(industryRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}
