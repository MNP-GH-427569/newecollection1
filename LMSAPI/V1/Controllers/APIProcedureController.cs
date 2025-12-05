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
    [Route("api/v1/APIProcedures")]
    public class APIProcedureController : Controller
    {
        [HttpPost]
        public ActionResult<APIResponse> Get([FromBody]APIProcedureRequest aPIRequest)
        {
            if (ModelState.IsValid)
            {
                APIProcedureManager APIManager = new APIProcedureManager();
                return Ok(APIManager.GetAPIData(aPIRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}
