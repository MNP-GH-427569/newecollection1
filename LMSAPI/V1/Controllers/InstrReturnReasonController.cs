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
    [Route("api/v1/InstrumentReturnReason")]
    public class InstrReturnReasonController : Controller
    {
        [HttpGet("getInstrReturnReasonData")]
        public ActionResult<InstrReturnReasonResponse> Get(GeneralRequest generalRequest)
        {
            if (ModelState.IsValid)
            {
                InstrReturnReasonManager instrReturnReasonManager = new InstrReturnReasonManager();
                return Ok(instrReturnReasonManager.GetInstrReturnReason(generalRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost]
        public ActionResult<InstrReturnReasonResponse> Post([FromBody]InstrReturnReasonRequest instrReturnReasonRequest)
        {
            if (ModelState.IsValid)
            {
                InstrReturnReasonManager instrReturnReasonManager = new InstrReturnReasonManager();
                return Ok(instrReturnReasonManager.AddInstrumentReturnReason(instrReturnReasonRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("UpdateInstrumentReturnReason")]
        public ActionResult<InstrReturnReasonResponse> Put([FromBody]InstrReturnReasonRequest instrReturnReasonRequest)
        {
            if (ModelState.IsValid)
            {
                InstrReturnReasonManager instrReturnReasonManager = new InstrReturnReasonManager();
                return Ok(instrReturnReasonManager.UpdateInstrumentReturnReason(instrReturnReasonRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("DeleteInstrumentReturnReason")]
        public ActionResult<InstrReturnReasonResponse> Patch([FromBody]InstrReturnReasonRequest instrReturnReasonRequest)
        {
            if (ModelState.IsValid)
            {
                InstrReturnReasonManager instrReturnReasonManager = new InstrReturnReasonManager();
                return Ok(instrReturnReasonManager.DeleteInstrumentReturnReason(instrReturnReasonRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}
