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
    [Route("api/v1/Country")]
    public class CountryMasterController : Controller
    {
        [HttpGet("getCountries")]
        public ActionResult<CountryResponse> Get(int flag)
        {
            if (ModelState.IsValid)
            {
                CountryMasterManager countryMasterManager = new CountryMasterManager();
                return Ok(countryMasterManager.GetCountries(flag));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost]
        public ActionResult<CountryResponse> Post([FromBody]CountryRequest countryRequest)
        {
            if (ModelState.IsValid)
            {
                CountryMasterManager countryMasterManager = new CountryMasterManager();
                return Ok(countryMasterManager.AddCountries(countryRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("UpdateCountry")]
        public ActionResult<CountryResponse> Put([FromBody]CountryRequest countryRequest)
        {
            if (ModelState.IsValid)
            {
                CountryMasterManager countryMasterManager = new CountryMasterManager();
                return Ok(countryMasterManager.UpdateCountries(countryRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("DeleteCountry")]
        public ActionResult<CountryResponse> Patch([FromBody]CountryRequest countryRequest)
        {
            if (ModelState.IsValid)
            {
                CountryMasterManager countryMasterManager = new CountryMasterManager();
                return Ok(countryMasterManager.DeleteCountries(countryRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}
