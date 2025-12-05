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
    [Route("api/v1/Collection")]
    public class CollectionController : Controller
    {

        [HttpGet("getLoanDetails")]
        public ActionResult<LoanDtlsResponse> Get([FromQuery]LoanGetDataRequest loanGetDataRequest)
        {
            if (ModelState.IsValid)
            {
                CollectionManager collectionManager = new CollectionManager();
                return Ok(collectionManager.GetLoanDetails(loanGetDataRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        //[HttpPost]
        //public ActionResult<InstCollectionResponse> Post([FromBody]CollectionRequest collectionRequest)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        CollectionManager collectionManager = new CollectionManager();

        //        return Ok(collectionManager.AddInstCollection(collectionRequest));

        //    }
        //    else
        //    {
        //        return BadRequest(ModelState);
        //    }
        //}
        [HttpPost]
        public ActionResult<InstCollectionResponse> Post([FromBody]CollectionRequest collectionRequest)
        {
            if (ModelState.IsValid)
            {
                CollectionManager collectionManager = new CollectionManager();
                return Ok(collectionManager.AddInstCollection(collectionRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getLoanData")]
        public ActionResult<LoanSearchResponse> Get([FromQuery]LoanSearchRequest loanSearchRequest)
        {
            if (ModelState.IsValid)
            {
                CollectionManager collectionManager = new CollectionManager();
                return Ok(collectionManager.GetLoanData(loanSearchRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("AddInstCollectionMfn")]
        public ActionResult<InstCollectionResponse> AddInstCollectionMfn([FromBody]CollectionRequest collectionRequest)
        {
            if (ModelState.IsValid)
            {
                CollectionManager collectionManager = new CollectionManager();
                return Ok(collectionManager.AddInstCollectionMfn(collectionRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("InstCollectionList")]
        public ActionResult<CollectionResponse> PostDtl([FromBody]CollectionListRequest collectionDataRequest)
        {
            if (ModelState.IsValid)
            {
                CollectionBLL collBLL = new CollectionBLL();
                return Ok(collBLL.AddInstCollectionList(collectionDataRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getPaymentModes")]
        public ActionResult<PaymentModeResponse> GetPaymode()
        {
            if (ModelState.IsValid)
            {
                CollectionBLL collBLL = new CollectionBLL();
                return Ok(collBLL.GetPaymentModes());
            }
            else
            {
                return BadRequest(ModelState);
            }
        }


    }
}
