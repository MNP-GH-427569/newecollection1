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
    [Route("api/v1/IdentityType")]
    public class IdentityTypeController : Controller
    {

        [HttpGet("getIdentityType")]
        public ActionResult<IdentityTypeResponse> Get([FromQuery]FirmRequest firmRequest, int flag)
        {
            if (ModelState.IsValid)
            {
                IdentityTypeManager identityTypeManager = new IdentityTypeManager();
                return Ok(identityTypeManager.GetIdentityType(firmRequest, flag));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getIdentityTypeDetails")]
        public ActionResult<IdentityTypeResponse> Get(int identityTypeID)
        {
            if (ModelState.IsValid)
            {
                IdentityTypeManager identityTypeManager = new IdentityTypeManager();
                return Ok(identityTypeManager.GetIdentityTypeDetails(identityTypeID));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost]
        public ActionResult<IdentityTypeResponse> Post([FromBody]IdentityTypeRequest identityTypeRequest)
        {
            if (ModelState.IsValid)
            {
                IdentityTypeManager identityTypeManager = new IdentityTypeManager();
                return Ok(identityTypeManager.AddIdentityType(identityTypeRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("UpdateIdentityType")]
        public ActionResult<IdentityTypeResponse> Put([FromBody]IdentityTypeRequest identityTypeRequest)
        {
            if (ModelState.IsValid)
            {
                IdentityTypeManager identityTypeManager = new IdentityTypeManager();
                return Ok(identityTypeManager.UpdateIdentityType(identityTypeRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("DeleteIdentityType")]
        public ActionResult<IdentityTypeResponse> Patch([FromBody]IdentityTypeRequest identityTypeRequest)
        {
            if (ModelState.IsValid)
            {
                IdentityTypeManager identityTypeManager = new IdentityTypeManager();
                return Ok(identityTypeManager.DeleteIdentityType(identityTypeRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}


