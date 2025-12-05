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
    [Route("api/v1/APIS")]
    public class APIController : Controller
    {
        [HttpGet]
        public ActionResult<APIResponse> Get([FromQuery]FirmRequest firmRequest, int apiID, APIRequest aPIRequest)
        {
            if (ModelState.IsValid)
            {
                APIManager APIManager = new APIManager();
                return Ok(APIManager.GetAPIDetails(firmRequest, apiID, aPIRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost]
        public ActionResult<APIResponse> Post([FromBody]APIRequest aPIRequest, int apiID)
        {
            if (ModelState.IsValid)
            {
                APIManager APIManager = new APIManager();
                return Ok(APIManager.AddAPIData(aPIRequest, apiID));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("UpdateAPIS")]
        public ActionResult<APIResponse> Put([FromBody]APIRequest aPIRequest, int apiID)
        {
            if (ModelState.IsValid)
            {
                APIManager APIManager = new APIManager();
                return Ok(APIManager.UpdateAPIData(aPIRequest, apiID));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("DeleteAPIS")]
        public ActionResult<APIResponse> Patch([FromBody]APIRequest aPIRequest, int apiID)
        {
            if (ModelState.IsValid)
            {
                APIManager APIManager = new APIManager();
                return Ok(APIManager.DeleteAPIData(aPIRequest, apiID));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}
