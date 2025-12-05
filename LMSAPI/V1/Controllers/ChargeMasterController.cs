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
    [Route("api/v1/Charges")]
    public class ChargeMasterController : Controller
    {
        [HttpGet]
        public ActionResult<ChargeMasterResponse> Get([FromQuery]GeneralRequest generalRequest, int flag)
        {
            if (ModelState.IsValid)
            {
                ChargeMasterManager chargeMasterManager = new ChargeMasterManager();
                return Ok(chargeMasterManager.GetChargesDetails(generalRequest, flag));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost]
        public ActionResult<ChargeMasterResponse> Post([FromBody]ChargeMasterRequest chargeMasterRequest)
        {
            if (ModelState.IsValid)
            {
                ChargeMasterManager chargeMasterManager = new ChargeMasterManager();
                return Ok(chargeMasterManager.AddCharges(chargeMasterRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("UpdateChargeMaster")]
        public ActionResult<ChargeMasterResponse> Put([FromBody]ChargeMasterRequest chargeMasterRequest)
        {
            if (ModelState.IsValid)
            {
                ChargeMasterManager chargeMasterManager = new ChargeMasterManager();
                return Ok(chargeMasterManager.UpdateCharges(chargeMasterRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("DeleteChargeMaster")]
        public ActionResult<ChargeMasterResponse> Patch([FromBody]ChargeMasterRequest chargeMasterRequest)
        {
            if (ModelState.IsValid)
            {
                ChargeMasterManager chargeMasterManager = new ChargeMasterManager();
                return Ok(chargeMasterManager.DeleteCharges(chargeMasterRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}
