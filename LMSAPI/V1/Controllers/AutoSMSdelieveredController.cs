using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LMSAPI.V1.Models.Response;
using LMSAPI.V1.Models.Request;
using LMSAPI.V1.BLL;



namespace LMSAPI.V1.Controllers
{
    [Produces("application/json")]
    [Route("api/v1/AutoSMSdelievered ")]
    public class AutoSMSdelieveredController: Controller
    {
      
        [HttpPost("AutoSMSforDueEmi")]
        public ActionResult<AutoSMSdeliveredResponce> Post([FromBody]AutoSMSdeliveredRequest autoSMSdeliveredRequest)
        {
            if (ModelState.IsValid)
            {
                AutoSMSdelieveredManagers mng = new AutoSMSdelieveredManagers();
                return Ok(mng.DueEmiSMS(autoSMSdeliveredRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }




    }
}
