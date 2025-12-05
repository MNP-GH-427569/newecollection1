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
    [Route("api/v1/CustomerGroup")]
    public class CustomerGroupController : Controller
    {
        [HttpGet]
        public ActionResult<CustomerGroupResponse> Get(FirmRequest _firmRequest, int flag)
        {
            if (ModelState.IsValid)
            {
                CustomerGroupManager customerGroupManager = new CustomerGroupManager();
                return Ok(customerGroupManager.GetCustomerGroups(_firmRequest, flag));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}
