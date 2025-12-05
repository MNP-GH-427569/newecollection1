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
    [Route("api/v1/RepaymentConfiguration")]
    public class RepaymentConfigController : Controller
    {
        [HttpGet("getRepaymentConfigurationData")]
        public ActionResult<RepaymentConfigResponse> Get(GeneralRequest generalRequest)
        {
            if (ModelState.IsValid)
            {
                RepaymentConfigManager repaymentConfigManager = new RepaymentConfigManager();
                return Ok(repaymentConfigManager.GetRepaymentConfigData(generalRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost]
        public ActionResult<RepaymentConfigResponse> Post([FromBody]RepaymentConfigRequest repaymentConfigRequest)
        {
            if (ModelState.IsValid)
            {
                RepaymentConfigManager repaymentConfigManager = new RepaymentConfigManager();
                return Ok(repaymentConfigManager.AddRepaymentConfig(repaymentConfigRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("UpdateRepaymentConfiguration")]
        public ActionResult<RepaymentConfigResponse> Put([FromBody]RepaymentConfigRequest repaymentConfigRequest)
        {
            if (ModelState.IsValid)
            {
                RepaymentConfigManager repaymentConfigManager = new RepaymentConfigManager();
                return Ok(repaymentConfigManager.UpdateRepaymentConfig(repaymentConfigRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("DeleteRepaymentConfiguration")]
        public ActionResult<RepaymentConfigResponse> Patch([FromBody]RepaymentConfigRequest repaymentConfigRequest)
        {
            if (ModelState.IsValid)
            {
                RepaymentConfigManager repaymentConfigManager = new RepaymentConfigManager();
                return Ok(repaymentConfigManager.DeleteRepaymentConfig(repaymentConfigRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}
