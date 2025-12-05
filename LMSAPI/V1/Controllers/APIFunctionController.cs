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
    [Route("api/v1/APIFunctions")]
    public class APIFunctionController : Controller
    {
        [HttpPost]
        public ActionResult<APIResponse> Get([FromBody]APIFunctionRequest aPIRequest, int isTablewise)
        {
            if (ModelState.IsValid)
            {
                APIFunctionManager APIManager = new APIFunctionManager();
                return Ok(APIManager.GetAPIData(aPIRequest, isTablewise));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}
