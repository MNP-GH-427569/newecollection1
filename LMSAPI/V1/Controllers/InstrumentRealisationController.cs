using System;
using System.Collections.Generic;
using System.Linq;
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
    [Route("api/v1/InstrumentRealisation")]
    public class InstrumentRealisationController : Controller
    {
        [HttpGet("getPendingClearanceList")]
        public ActionResult<InstrumentRealisationResponse> Get([FromQuery]PendingClearanceRequest pendingClearanceRequest)
        {
            if (ModelState.IsValid)
            {
                InstrumentRealisationManager instrumentRealisationManager = new InstrumentRealisationManager();
                return Ok(instrumentRealisationManager.GetPendingClearanceList(pendingClearanceRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost]
        public ActionResult<InstrumentRealisationResponse> Post([FromBody]InstrumentRealisationRequest instrumentRealisationRequest)
        {
            if (ModelState.IsValid)
            {
                InstrumentRealisationManager instrumentRealisationManager = new InstrumentRealisationManager();
                return Ok(instrumentRealisationManager.AddInstrumentRealisation(instrumentRealisationRequest));

            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("BulkRealisation")]
        public ActionResult<BulkRealisationResponse> Bulk([FromBody]InstrumentBulkRealisationRequest instrumentRealisationRequest)
        {

            if (ModelState.IsValid)
            {
                InstrumentRealisationManager instrumentRealisationManager = new InstrumentRealisationManager();
                return Ok(instrumentRealisationManager.BulkInstrumentRealisation(instrumentRealisationRequest));

            }
            else
            {
                return BadRequest(ModelState);
            }
        }

    }
}
