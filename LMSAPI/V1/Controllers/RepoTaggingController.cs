using LMSAPI.V1.BLL;
using LMSAPI.V1.Models.Request;
using LMSAPI.V1.Models.Response;
using Microsoft.AspNetCore.Mvc;


namespace LMSAPI.V1.Controllers
{

    [Produces("application/json")]
    [Route("api/v1/RepoTagging")]
    public class RepoTaggingController : Controller
    {

        RepoTaggingManager agentManager = new RepoTaggingManager();


        [HttpPost]
        public ActionResult<CheckResponse> Post([FromBody]CheckRquest Request)
        {


            if (ModelState.IsValid)
            {

                return Ok(agentManager.repotagging(Request));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPost("repo")]
        public ActionResult<CheckrepResponse> repoName([FromBody]CheckrepRquest Request)
        {


            if (ModelState.IsValid)
            {

                return Ok(agentManager.repo(Request));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

       

    }
}