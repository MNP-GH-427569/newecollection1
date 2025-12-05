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
    [Route("api/v1/Purpose")]
    public class PurposeMasterController : Controller
    {
        [HttpPost("getPurpose")]
        public ActionResult<PurposeMasterResponse> Get([FromBody]FirmRequest firmRequest, int flag)
        {
            if (ModelState.IsValid)
            {
                PurposeMasterManager purposeMasterManager = new PurposeMasterManager();
                return Ok(purposeMasterManager.GetPurposeDetails(firmRequest, flag));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("getPurposeProductDtls")]
        public ActionResult<PurposeMasterResponse> Get(int purposeID, [FromBody]FirmRequest firmRequest)
        {
            if (ModelState.IsValid)
            {
                PurposeMasterManager purposeMasterManager = new PurposeMasterManager();
                return Ok(purposeMasterManager.GetPurposeProductDtls(purposeID, firmRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("AddPurpose")]
        public ActionResult<PurposeMasterResponse> Post([FromBody]PurposeMasterRequest purposeMasterRequest)
        {
            if (ModelState.IsValid)
            {
                PurposeMasterManager purposeMasterManager = new PurposeMasterManager();
                return Ok(purposeMasterManager.AddPurpose(purposeMasterRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("UpdatePurpose")]
        public ActionResult<PurposeMasterResponse> Put([FromBody]PurposeMasterRequest purposeMasterRequest)
        {
            if (ModelState.IsValid)
            {
                PurposeMasterManager purposeMasterManager = new PurposeMasterManager();
                return Ok(purposeMasterManager.UpdatePurpose(purposeMasterRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("DeletePurpose")]
        public ActionResult<PurposeMasterResponse> Patch([FromBody]PurposeMasterRequest purposeMasterRequest)
        {
            if (ModelState.IsValid)
            {
                PurposeMasterManager purposeMasterManager = new PurposeMasterManager();
                return Ok(purposeMasterManager.DeletePurpose(purposeMasterRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }


}
