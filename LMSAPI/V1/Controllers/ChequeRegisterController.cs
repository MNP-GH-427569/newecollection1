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
    [Route("api/v1/ChequeRegister")]
    public class ChequeRegisterController : Controller
    {
        ChequeRegisterManager chequeManager = new ChequeRegisterManager();
        [HttpGet]
        public ActionResult<ChequeRegisterResponse> Get([FromQuery]ChequeRegisterRequest registerRequest)
        {
            if (ModelState.IsValid)
            {

                return Ok(chequeManager.GetDetails(registerRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("Updation")]
        public ActionResult<ChequeUpadateResponse> PostPDDUpdation([FromBody]ChequeUpdateRequest updateRequest)
        {
            if (ModelState.IsValid)
            {
                ChequeUpadateResponse applicationPDDResponse = chequeManager.Update(updateRequest);
                return Ok(applicationPDDResponse);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}
