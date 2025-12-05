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
    [Route("api/v1/City")]
    public class CityMasterController : Controller
    {
        [HttpGet]
        public ActionResult<CityMasterResponse> Get(int flag, int districtID)
        {
            if (ModelState.IsValid)
            {
                CityMasterManager cityMasterManager = new CityMasterManager();
                return Ok(cityMasterManager.GetCities(flag, districtID));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}
