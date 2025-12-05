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
    [Route("api/v1/Employers")]
    public class EmployerMasterController : Controller
    {
        [HttpGet]
        public ActionResult<EmployerMasterResponse> Get([FromQuery]FirmRequest firmRequest, int flag)
        {
            if (ModelState.IsValid)
            {
                EmployerMasterManager employerMasterManager = new EmployerMasterManager();
                return Ok(employerMasterManager.GetEmployers(flag, firmRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost]
        public ActionResult<EmployerMasterResponse> Post([FromBody]EmployerMasterRequest employerMasterRequest)
        {
            if (ModelState.IsValid)
            {
                EmployerMasterManager employerMasterManager = new EmployerMasterManager();
                return Ok(employerMasterManager.AddEmployers(employerMasterRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("UpdateEmployers")]
        public ActionResult<EmployerMasterResponse> Put([FromBody]EmployerMasterRequest employerMasterRequest)
        {
            if (ModelState.IsValid)
            {
                EmployerMasterManager employerMasterManager = new EmployerMasterManager();
                return Ok(employerMasterManager.UpdateEmployers(employerMasterRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("DeleteEmployers")]
        public ActionResult<EmployerMasterResponse> Patch([FromBody]EmployerMasterRequest employerMasterRequest)
        {
            if (ModelState.IsValid)
            {
                EmployerMasterManager employerMasterManager = new EmployerMasterManager();
                return Ok(employerMasterManager.DeleteEmployers(employerMasterRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}
