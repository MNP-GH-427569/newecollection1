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
    [Route("api/v1/Voucher")]
    public class VoucherController : Controller
    {
        [HttpGet("getVoucherDetails")]
        public ActionResult<GetVoucherResponse> Get([FromQuery]GetVoucherRequest Request)
        {
            if (ModelState.IsValid)
            {
                VoucherManager vouchermanager = new VoucherManager();
                return Ok(vouchermanager.GetVoucherDetails(Request));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}
