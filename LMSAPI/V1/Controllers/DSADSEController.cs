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
    [Route("api/v1/DSADSE")]
    public class DSADSEController : Controller
    {
        [HttpPost]
        public ActionResult<DSAResponse> Post([FromBody]DSARequest dSARequest)
        {
            if (ModelState.IsValid)
            {
                DSADSEManager dSAManager = new DSADSEManager();
                return Ok(dSAManager.AddDsaDse(dSARequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("UpdateDSA")]
        public ActionResult<DSAResponse> Put([FromBody]DSARequest dSARequest)
        {
            if (ModelState.IsValid)
            {
                DSADSEManager dSAManager = new DSADSEManager();
                return Ok(dSAManager.UpdateDsaDse(dSARequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("DeleteDSA")]
        public ActionResult<DSAResponse> Patch([FromBody]DSARequest dSARequest)
        {
            if (ModelState.IsValid)
            {
                DSADSEManager dSAManager = new DSADSEManager();
                return Ok(dSAManager.DeleteDSAData(dSARequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getDSAData")]
        public ActionResult<DSAResponse> Get([FromQuery]GeneralRequest generalRequest)
        {
            if (ModelState.IsValid)
            {
                DSADSEManager dSAManager = new DSADSEManager();
                return Ok(dSAManager.GetDSAData(generalRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpGet("getDSABranchData")]
        public ActionResult<DSABranchResponse> Get([FromQuery]FirmRequest firmRequest, int dsaID)
        {
            if (ModelState.IsValid)
            {
                DSADSEManager dSAManager = new DSADSEManager();
                return Ok(dSAManager.GetDSABranchDtls(firmRequest, dsaID));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getDSAAgentData")]
        public ActionResult<DSAAgentResponse> Get()
        {
            if (ModelState.IsValid)
            {
                DSADSEManager dSAManager = new DSADSEManager();
                return Ok(dSAManager.GetDSAAgentDtls());
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}
