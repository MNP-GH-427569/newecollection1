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
    [Route("api/v1/CollectionReversal")]
    public class CollectionReversalController : Controller
    {
        [HttpGet("getCollectionData")]
        public ActionResult<CollectionDataResponse> Get([FromQuery]LoanDataRequest loanDataRequest)
        {
            if (ModelState.IsValid)
            {
                CollectionReversalManager collectionReversalManager = new CollectionReversalManager();
                return Ok(collectionReversalManager.GetCollectionData(loanDataRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost]
        public ActionResult<CollectionReversalResponse> Post([FromBody]CollectionReversalRequest collectionReversalRequest)
        {
            if (ModelState.IsValid)
            {
                CollectionReversalManager collectionReversalManager = new CollectionReversalManager();

                return Ok(collectionReversalManager.CollectionReversalRequest(collectionReversalRequest));

            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}
