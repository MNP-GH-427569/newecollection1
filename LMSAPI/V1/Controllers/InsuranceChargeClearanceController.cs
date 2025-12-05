using APIBaseClassLibrary.V1.Controllers;
using LMSAPI.V1.BLL;
using LMSAPI.V1.Models.Request;
using LMSAPI.V1.Models.Response;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPI.V1.Controllers
{
    [Produces("application/json")]
    [Route("api/v1/InsuranceChargeClearance")]
    public class InsuranceChargeClearanceController : BaseController
    {
        [HttpPost("GetData")]
        public ActionResult<InsuranceChargeClearanceResponse> Post([FromBody]InsuranceChargeClearanceRequest request)
        {
            if (ModelState.IsValid)
            {
                InsuranceChargeClearanceManager manager = new InsuranceChargeClearanceManager();
                return Ok(manager.GetData(request));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("Add")]
        public ActionResult<InstrumentRealisationResponse> Post([FromBody]InstrumentRealisationRequest instrumentRealisationRequest)
        {
            if (ModelState.IsValid)
            {
                InsuranceChargeClearanceManager manager = new InsuranceChargeClearanceManager();
                return Ok(manager.AddChargeRealization(instrumentRealisationRequest));

            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}
