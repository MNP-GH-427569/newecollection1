using LMSAPI.V1.Models.Response;
using LMSAPIGen.V1.Controllers;
using LMSAPIGen.V1.Models.Request;
using LMSAPIGen.V1.Models.Response;
using LMSAPIGen.V1.Utilities;
using Microsoft.AspNetCore.Mvc;


namespace LMSAPI.V1.Controllers
{
   [TokenValidator]
    [Produces("application/json")]
    [Route("api/v1/RepoTagging")]
    public class RepoTaggingController : Controller  
    {

        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();

        [HttpPost]
        public ActionResult<CheckResponse> Post([FromBody]EncryptedRequest Request)
        {


            if (ModelState.IsValid)
            {

                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/RepoTagging";
                EncryptedResponse nwresponsee = generalUtility.InvokePostHttp(str,Uri);
                return Ok(nwresponsee);



            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPost("repo")]
        public ActionResult<CheckrepResponse> repoName([FromBody]EncryptedRequest Request)
        {


            if (ModelState.IsValid)
            {

                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/RepoTagging/repo";
                EncryptedResponse nwresponsee = generalUtility.InvokePostHttp(str, Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }





       

    }
}