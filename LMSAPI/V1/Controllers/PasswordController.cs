using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using LMSAPI.V1.BLL;
using LMSAPI.V1.Models.Response;
using LMSAPI.V1.Models.Properties;
using LMSAPI.V1.Models.Request;


namespace LMSAPI.V1.Controllers
{
    [Produces("application/json")]
    [Route("api/v1/ChangePassword")]
    public class PasswordController : Controller
    {
        [HttpPost]
        public ActionResult<PasswordResponse> Post([FromBody]PasswordRequest passwordReq)
        {
            if (ModelState.IsValid)
            {
                PasswordManager passwordManage = new PasswordManager();
                PasswordResponse passwordRes = passwordManage.changePassword(passwordReq);
                return passwordRes;

            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}
