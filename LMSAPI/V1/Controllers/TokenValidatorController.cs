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
    [Route("api/v1/TokenValidator")]
    public class TokenValidatorController : Controller
    {
        TokenValidatorBLL bll = new TokenValidatorBLL();
        [HttpPost("TokenValidate")]
        public ActionResult<ValidTokenResponse> Token([FromBody] ValidTokenRequest request)
        {
            if (ModelState.IsValid)
            {
                return Ok(bll.ValidToken(request));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("ValidateTokenWithEmpCode")]
        public ActionResult<ValidTokenResponse> ValidateTokenWithEmpCode([FromBody] ValidateTokenWithEmpcodeRequest request)
        {
            if (ModelState.IsValid)
            {
                return Ok(bll.ValidateTokenWithEmpCode(request));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("updateTokenWhenLogout")]
        public ActionResult<updateTokenWhenLogoutResponse> updateTokenWhenLogout([FromBody] ValidateTokenWithEmpcodeRequest request)
        {
            if (ModelState.IsValid)
            {
                return Ok(bll.updateTokenWhenLogout(request));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPost("GetotpemployeeData")]
        public ActionResult<EmployeResponse> GetotpemployeeData([FromBody] EmployeRequest request)
        {
            if (ModelState.IsValid)
            {
                return Ok(bll.GetotpemployeeData(request));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}
