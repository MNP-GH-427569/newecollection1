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
    [Route("api/v1/Excelupload")]

    public class ExceluploadController : Controller
    {
        ExceluploadManager manager = new ExceluploadManager();
        [HttpPost("Excelupload")]
        public ActionResult<ExceluploadResponse> Excelupload([FromBody]ExceluploadRequest request)
        {
            if (ModelState.IsValid)
            {
                ExceluploadResponse Response = manager.Excelupload(request);
                return Ok(Response);
                /* ChargeBulkUploadManager chargebulkupload1 = new ChargeBulkUploadManager();
                 return Ok(chargebulkupload1.ChargeUploadMakerChecker1(Request));*/
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

    }
}
