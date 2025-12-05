using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using LMSAPIGen.V1.Models.Request;
using LMSAPIGen.V1.Models.Response;
using LMSAPIGen.V1.Utilities;
namespace LMSAPIGen.V1.Controllers
{

    [Produces("application/json")]
    [Route("api/v1/Queries")]
    public class QueryExecuteController : Controller
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();
        [HttpGet("getQueryData")]
        public ActionResult<QueryExecuteResponse> Get([FromQuery]QueryExecuteRequest queryExecuteRequest)
        {
            if (ModelState.IsValid)
            {
                string Uri = appConfiguration.BaseUrlGen + "v1/Queries/getQueryData?QUERY=" + queryExecuteRequest.QUERY + "";
                QueryExecuteResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<QueryExecuteResponse>(Uri, null);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost]
        public ActionResult<QueryExecuteResponse> Post([FromBody]QueryExecuteRequest queryExecuteRequest)
        {
            if (ModelState.IsValid)
            {
                string Uri = appConfiguration.BaseUrlGen + "v1/Queries";
                QueryExecuteResponse response = generalUtility.InvokePostHttpClient<QueryExecuteResponse, QueryExecuteRequest>(queryExecuteRequest, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
       
    }
}
