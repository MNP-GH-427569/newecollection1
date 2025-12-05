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
    [Route("api/v1/ZipCode")]
    public class ZipCodeController : Controller
    {
        [HttpGet("getZipCodeDetails")]
        public ActionResult<ZipCodeResponse> Get(int flag, int districtID)
        {
            if (ModelState.IsValid)
            {
                ZipCodeManager zipCodeManager = new ZipCodeManager();
                return Ok(zipCodeManager.GetZipCodeDetails(flag, districtID));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getZipCodeData")]
        public ActionResult<ZipCodeResponse> Get(int zipcode)
        {
            if (ModelState.IsValid)
            {
                ZipCodeManager zipCodeManager = new ZipCodeManager();
                return Ok(zipCodeManager.GetZipCodeData(zipcode));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost]
        public ActionResult<ZipCodeResponse> Post([FromBody]ZipCodeRequest zipCodeRequest)
        {
            if (ModelState.IsValid)
            {
                ZipCodeManager zipCodeManager = new ZipCodeManager();
                return Ok(zipCodeManager.AddZipCodes(zipCodeRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("UpdateZipCode")]
        public ActionResult<ZipCodeResponse> Put([FromBody]ZipCodeRequest zipCodeRequest)
        {
            if (ModelState.IsValid)
            {
                ZipCodeManager zipCodeManager = new ZipCodeManager();
                return Ok(zipCodeManager.UpdateZipCodes(zipCodeRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("DeleteZipCode")]
        public ActionResult<ZipCodeResponse> Patch([FromBody]ZipCodeRequest zipCodeRequest)
        {
            if (ModelState.IsValid)
            {
                ZipCodeManager zipCodeManager = new ZipCodeManager();
                return Ok(zipCodeManager.DeleteZipCodes(zipCodeRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}
