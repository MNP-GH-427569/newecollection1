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
    [Route("api/v1/Dashboard")]
    public class DashboardController : Controller
    {
        [HttpGet("getDisbursementDB")]
        public ActionResult<DisbursementDBResponse> Get(int firmId, int flag)
        {
            if (ModelState.IsValid)
            {
                DashboardManager dashboardManager = new DashboardManager();
                return Ok(dashboardManager.GetDashBoardData(firmId, flag));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpGet("getBucketDB")]
        public ActionResult<BucketDBResponse> Get(int bucket)
        {
            if (ModelState.IsValid)
            {
                DashboardManager dashboardManager = new DashboardManager();
                return Ok(dashboardManager.GetBucketData(bucket));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}

