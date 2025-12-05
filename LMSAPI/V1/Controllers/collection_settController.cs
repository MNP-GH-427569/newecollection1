using LMSAPI.V1.BLL;
using LMSAPI.V1.Models.Request;
using LMSAPI.V1.Models.Response;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPI.V1.Controllers
{
    [Produces("application/json")]
    [Route("api/v1/collection_sett")]
    public class collection_settController : Controller
    {
        [HttpGet("getLoanDetail_sett")]
        public ActionResult<LoanDetailsResponse> Getdtl([FromQuery]LoanGetDataRequest loanGetDataRequest)
        {
            if (ModelState.IsValid)
            {
                collection_settManager collectionManager = new collection_settManager();
                return Ok(collectionManager.GetLoanDetail_s(loanGetDataRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getInstDetails_sett")]
        public ActionResult<InstallmentDtlResponse> Get([FromQuery]CustomerGetRequest customerGetRequest)
        {
            if (ModelState.IsValid)
            {
                collection_settManager collectionManager = new collection_settManager();
                return Ok(collectionManager.GetCustomerDetails_s(customerGetRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost]
        public ActionResult<InstCollectionResponse> Post([FromBody]CollectionRequest collectionRequest)
        {
            if (ModelState.IsValid)
            {
                collection_settManager collectionManager = new collection_settManager();
                return Ok(collectionManager.AddInstCollection_s(collectionRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

    }
}
