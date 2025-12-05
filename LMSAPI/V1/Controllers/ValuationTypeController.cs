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
    [Route("api/v1/ValuationType")]
    public class ValuationTypeController : Controller
    {
        [HttpGet]
        public ActionResult<ValuationTypeResponse> Get(int flag, GeneralRequest generalRequest)
        {
            if (ModelState.IsValid)
            {
                ValuationTypeManager valuationTypeManager = new ValuationTypeManager();
                return Ok(valuationTypeManager.GetValuationTypeDetails(flag, generalRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost]
        public ActionResult<ValuationTypeResponse> Post([FromBody]ValuationTypeRequest valuationTypeRequest)
        {
            if (ModelState.IsValid)
            {
                ValuationTypeManager valuationTypeManager = new ValuationTypeManager();
                return Ok(valuationTypeManager.AddValuationType(valuationTypeRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("UpdateValuationType")]
        public ActionResult<ValuationTypeResponse> Put([FromBody]ValuationTypeRequest valuationTypeRequest)
        {
            if (ModelState.IsValid)
            {
                ValuationTypeManager valuationTypeManager = new ValuationTypeManager();
                return Ok(valuationTypeManager.UpdateValuationType(valuationTypeRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("DeleteValuationType")]
        public ActionResult<ValuationTypeResponse> Patch([FromBody]ValuationTypeRequest valuationTypeRequest)
        {
            if (ModelState.IsValid)
            {
                ValuationTypeManager valuationTypeManager = new ValuationTypeManager();
                return Ok(valuationTypeManager.DeleteValuationType(valuationTypeRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}
