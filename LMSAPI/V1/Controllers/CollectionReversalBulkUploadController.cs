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
    [Route("api/v1/CollectionReversalBulkUpload")]
    public class CollectionReversalBulkUploadController : Controller
    {
        CollectionReversalBulkUploadManager manager = new CollectionReversalBulkUploadManager();
        [HttpPost]
        public ActionResult<CollectionReversalBulkUploadResponse> Post([FromBody]CollectionRevBulkUploadRequest request)
        {
            if (ModelState.IsValid)
            {
                CollectionReversalBulkUploadResponse Response = manager.CollectionReversalBulkUpload(request);
                return Ok(Response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}
