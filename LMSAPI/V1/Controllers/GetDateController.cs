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
    [Route("api/v1/GetDate")]
    public class GetDateController : Controller
    {
        [HttpGet]
        public ActionResult<GetDateResponse> Get([FromQuery]GetDtRequest getDateRequest)
        {
            if (ModelState.IsValid)
            {
                GetDateManager getDateManager = new GetDateManager();
                return Ok(getDateManager.getDateDetails(getDateRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost]
        public ActionResult<GetDateResponse> Post([FromBody]GetDateRequest getDateRequest)
        {
            if (ModelState.IsValid)
            {
                GetDateManager getDateManager = new GetDateManager();
                return Ok(getDateManager.AddDateData(getDateRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}
