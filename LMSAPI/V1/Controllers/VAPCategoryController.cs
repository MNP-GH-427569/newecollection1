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
    [Route("api/v1/VAPCategory")]
    public class VAPCategoryController : Controller
    {
        [HttpGet]
        public ActionResult<VAPCategoryResponse> Get(int flag, GeneralRequest generalRequest)
        {
            if (ModelState.IsValid)
            {
                VAPCategoryManager vAPCategoryManager = new VAPCategoryManager();
                return Ok(vAPCategoryManager.GetVAPCategoryDetails(flag, generalRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost]
        public ActionResult<VAPCategoryResponse> Post([FromBody]VAPCategoryRequest vAPCategoryRequest)
        {
            if (ModelState.IsValid)
            {
                VAPCategoryManager vAPCategoryManager = new VAPCategoryManager();
                return Ok(vAPCategoryManager.AddVAPCategory(vAPCategoryRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("UpdateVAPCategory")]
        public ActionResult<VAPCategoryResponse> Put([FromBody]VAPCategoryRequest vAPCategoryRequest)
        {
            if (ModelState.IsValid)
            {
                VAPCategoryManager vAPCategoryManager = new VAPCategoryManager();
                return Ok(vAPCategoryManager.UpdateVAPCategory(vAPCategoryRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("DeleteVAPCategory")]
        public ActionResult<VAPCategoryResponse> Patch([FromBody]VAPCategoryRequest vAPCategoryRequest)
        {
            if (ModelState.IsValid)
            {
                VAPCategoryManager vAPCategoryManager = new VAPCategoryManager();
                return Ok(vAPCategoryManager.DeleteVAPCategory(vAPCategoryRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}
