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
    [Route("api/v1/SupervisorApproval")]
    public class SupervisorApprovalController : Controller
    {
        [HttpGet("getEmployeeData")]
        public ActionResult<SupervisorApprovalResponse> Get(EmployeeDataRequest employeeDataRequest)
        {
            if (ModelState.IsValid)
            {
                SupervisorApprovalManager supervisorApprovalManager = new SupervisorApprovalManager();
                return Ok(supervisorApprovalManager.GetEmployeeData(employeeDataRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPost]
        public ActionResult<SupervisorApprovalResponse> Post([FromBody]SupervisorApprovalRequest supervisorApprovalRequest)
        {
            if (ModelState.IsValid)
            {
                SupervisorApprovalManager supervisorApprovalManager = new SupervisorApprovalManager();
                return Ok(supervisorApprovalManager.AddSupervisorApproval(supervisorApprovalRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}
