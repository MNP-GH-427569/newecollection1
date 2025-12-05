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
    [Route("api/v1/CollReversalApproval")]
    public class CollReversalApprovalController : Controller
    {
        [HttpGet("getCollRequestData")]
        public ActionResult<CollRequestDataResponse> Get([FromQuery]CollRequestDataRequest collRequestDataRequest)
        {
            if (ModelState.IsValid)
            {
                CollReversalApprovalManager collReversalApprovalManager = new CollReversalApprovalManager();
                return Ok(collReversalApprovalManager.GetCollectionReqData(collRequestDataRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost]
        public ActionResult<LoanClosureApprovalResponse> Post([FromBody]CollReversalApprovalRequest collReversalApprovalRequest)
        {
            if (ModelState.IsValid)
            {
                CollReversalApprovalManager collReversalApprovalManager = new CollReversalApprovalManager();

                return Ok(collReversalApprovalManager.CollectionReversalApproval(collReversalApprovalRequest));

            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}
