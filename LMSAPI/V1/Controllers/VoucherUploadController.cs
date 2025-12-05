using APIBaseClassLibrary.V1.Controllers;
using APIBaseClassLibrary.V1.TokenAttribute;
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
    [Route("api/v1/VoucherUpload")]
    public class VoucherUploadController : BaseController
    {
        VoucherUploadManager manager = new VoucherUploadManager();
        [HttpPost]
        public ActionResult<VoucherUploadReqResponse> Post([FromBody]VoucherUploadReqRequest request)
        {
            if (ModelState.IsValid)
            {
                VoucherUploadReqResponse Response = manager.VoucherUploadRequestManager(request);
                return Ok(Response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}
