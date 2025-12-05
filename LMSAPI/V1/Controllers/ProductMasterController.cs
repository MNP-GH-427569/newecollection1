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
    [Route("api/v1/Products")]
    public class ProductMasterController : Controller
    {
        [HttpGet]
        public ActionResult<ProductMasterResponse> Get(int flag, [FromQuery]FirmRequest firmRequest)
        {
            if (ModelState.IsValid)
            {
                ProductMasterManager productMasterManager = new ProductMasterManager();
                return Ok(productMasterManager.GetProducts(flag, firmRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost]
        public ActionResult<ProductMasterResponse> Post([FromBody]ProductMasterRequest productMasterRequest)
        {
            if (ModelState.IsValid)
            {
                ProductMasterManager productMasterManager = new ProductMasterManager();
                return Ok(productMasterManager.AddProducts(productMasterRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("UpdateProducts")]
        public ActionResult<ProductMasterResponse> Put([FromBody]ProductMasterRequest productMasterRequest)
        {
            if (ModelState.IsValid)
            {
                ProductMasterManager productMasterManager = new ProductMasterManager();
                return Ok(productMasterManager.UpdateProducts(productMasterRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("DeleteProducts")]
        public ActionResult<ProductMasterResponse> Patch([FromBody]ProductMasterRequest productMasterRequest)
        {
            if (ModelState.IsValid)
            {
                ProductMasterManager productMasterManager = new ProductMasterManager();
                return Ok(productMasterManager.DeleteProducts(productMasterRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("GetProductAccno")]
        public ActionResult<ProductMasterResponse> GetProductAccno(int productid)
        {
            if (ModelState.IsValid)
            {
                ProductMasterManager productMasterManager = new ProductMasterManager();
                return Ok(productMasterManager.GetProductAccno(productid));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}
