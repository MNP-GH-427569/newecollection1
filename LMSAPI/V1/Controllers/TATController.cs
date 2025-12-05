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
    [Route("api/v1/TATEntry")]
    public class TATController : Controller
    {
        [HttpPost]
        public ActionResult<TATResponse> Post([FromQuery]TATEntryRequest tATEntryRequest)
        {
            if (ModelState.IsValid)
            {
                TATManager tATManager = new TATManager();
                return Ok(tATManager.AddTATEntry(tATEntryRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("UpdateTATEntry")]
        public ActionResult<TATResponse> Put([FromBody]TATEntryRequest tATEntryRequest)
        {
            if (ModelState.IsValid)
            {
                TATManager tATManager = new TATManager();
                return Ok(tATManager.UpdateTATEntry(tATEntryRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}

