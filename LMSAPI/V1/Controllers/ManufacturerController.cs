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
    [Route("api/v1/Manufacturers")]
    public class ManufacturerController : Controller
    {
        [HttpGet("getManufacturers")]
        public ActionResult<ManufacturerResponse> Get(int flag, [FromQuery]GeneralRequest generalRequest)
        {
            if (ModelState.IsValid)
            {
                ManufacturerManager manufacturerManager = new ManufacturerManager();
                return Ok(manufacturerManager.GetManufacturerData(flag, generalRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpGet("getManufacturersByAssetCat")]
        public ActionResult<ManufacturerResponse> GetMF(int flag, [FromQuery]GeneralRequest generalRequest, int assetCategoryId)
        {
            if (ModelState.IsValid)
            {
                ManufacturerManager manufacturerManager = new ManufacturerManager();
                return Ok(manufacturerManager.GetMFDataByAssetCate(flag, generalRequest, assetCategoryId));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost]
        public ActionResult<ManufacturerResponse> Post([FromBody]ManufacturerRequest manufacturerRequest)
        {
            if (ModelState.IsValid)
            {
                ManufacturerManager manufacturerManager = new ManufacturerManager();
                return Ok(manufacturerManager.AddManufacturers(manufacturerRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("UpdateManufacturers")]
        public ActionResult<ManufacturerResponse> Put([FromBody]ManufacturerRequest manufacturerRequest)
        {
            if (ModelState.IsValid)
            {
                ManufacturerManager manufacturerManager = new ManufacturerManager();
                return Ok(manufacturerManager.UpdateManufacturers(manufacturerRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("DeleteManufacturers")]
        public ActionResult<ManufacturerResponse> Patch([FromBody]ManufacturerRequest manufacturerRequest)
        {
            if (ModelState.IsValid)
            {
                ManufacturerManager manufacturerManager = new ManufacturerManager();
                return Ok(manufacturerManager.DeleteManufacturers(manufacturerRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }


}
