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
    [Route("api/v1/Queries")]
    public class QueryExecuteController : Controller
    {
        [HttpGet("getQueryData")]
        public ActionResult<QueryExecuteResponse> Get([FromQuery]QueryExecuteRequest queryExecuteRequest)
        {
            if (ModelState.IsValid)
            {
                QueryExecuteManager queryExecuteManager = new QueryExecuteManager();
                return Ok(queryExecuteManager.GetData(queryExecuteRequest));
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
                QueryExecuteManager queryExecuteManager = new QueryExecuteManager();
                return Ok(queryExecuteManager.AddData(queryExecuteRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

    }
}
