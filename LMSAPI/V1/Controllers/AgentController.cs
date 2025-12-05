using LMSAPI.V1.BLL;
using LMSAPI.V1.Models.Request;
using LMSAPI.V1.Models.Response;
using Microsoft.AspNetCore.Mvc;


namespace LMSAPI.V1.Controllers
{
    [Produces("application/json")]
    [Route("api/v1/Agent")]
    public class AgentController : Controller
    {
        AgentManager agentManager = new AgentManager();

        [HttpPost("AddAgent")]
        public ActionResult<AddAgentResponse> Post([FromBody]AddAgentRequest objRequest)
        {
            if (ModelState.IsValid)
            {

                return Ok(agentManager.AddAgent(objRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPost("GetAgent")]
        public ActionResult<AgentResponse> Post([FromBody]AgentRequest objRequest)
        {

            if (ModelState.IsValid)
            {
                return Ok(agentManager.GetAgent(objRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}
