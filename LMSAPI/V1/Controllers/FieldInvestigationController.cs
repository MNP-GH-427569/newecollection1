using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LMSAPI.V1.BLL;
using LMSAPI.V1.Models.Request;
using LMSAPI.V1.Models.Response;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LMSAPI.V1.Controllers
{
    [Produces("application/json")]
    [Route("api/v1/Fieldverfication")]
    [ApiController]
    public class FieldInvestigationController : ControllerBase
    {
        [HttpPost("Assign")]
        public ActionResult<FieldInvestigationResponse> Post([FromBody]FieldInvestigationRequest documentRequest)
        {
            if (ModelState.IsValid)
            {
                FieldInvestigationBLL FLV = new FieldInvestigationBLL();
                return Ok(FLV.FieldInvenstAdd(documentRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}