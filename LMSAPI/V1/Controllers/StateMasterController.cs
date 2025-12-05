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
    [Route("api/v1/States")]
    public class StateMasterController : Controller
    {
        [HttpGet("getStates")]
        public ActionResult<StateMasterResponse> Get(int flag, int countryID)
        {
            if (ModelState.IsValid)
            {
                StateMasterManager stateMasterManager = new StateMasterManager();
                return Ok(stateMasterManager.GetStates(flag, countryID));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost]
        public ActionResult<StateMasterResponse> Post([FromBody]StateMasterRequest stateMasterRequest)
        {
            if (ModelState.IsValid)
            {
                StateMasterManager stateMasterManager = new StateMasterManager();
                return Ok(stateMasterManager.AddStates(stateMasterRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("UpdateStates")]
        public ActionResult<StateMasterResponse> Put([FromBody]StateMasterRequest stateMasterRequest)
        {
            if (ModelState.IsValid)
            {
                StateMasterManager stateMasterManager = new StateMasterManager();
                return Ok(stateMasterManager.UpdateStates(stateMasterRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("DeleteStates")]
        public ActionResult<StateMasterResponse> Patch([FromBody]StateMasterRequest stateMasterRequest)
        {
            if (ModelState.IsValid)
            {
                StateMasterManager stateMasterManager = new StateMasterManager();
                return Ok(stateMasterManager.DeleteStates(stateMasterRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}
