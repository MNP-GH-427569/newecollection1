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
    [Route("api/v1/Policies")]
    public class PolicyController : Controller
    {
        [HttpGet]
        public ActionResult<PolicyResponse> Get([FromQuery]GeneralRequest generalRequest, int flag)
        {
            if (ModelState.IsValid)
            {
                PolicyManager policyManager = new PolicyManager();
                return Ok(policyManager.GetPolicies(generalRequest, flag));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getPolicyChkDetails")]
        public ActionResult<PolicyChkResponse> Get([FromQuery]PolicyInputRequest policyInputRequest)
        {
            if (ModelState.IsValid)
            {
                PolicyManager policyManager = new PolicyManager();
                return Ok(policyManager.GetPOlicyChkDetails(policyInputRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getPolicyChkDtls")]//TEMPCUST
        public ActionResult<PolicyChkResponse> GetData([FromQuery]PolicyInputRequest policyInputRequest)
        {
            if (ModelState.IsValid)
            {
                PolicyManager policyManager = new PolicyManager();
                return Ok(policyManager.GetPOlicyChkDtls(policyInputRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        //[HttpPost]
        //public ActionResult<UserSMSEmailResponse> Post([FromBody]UserSMSEmailRequest userSMSEmailRequest)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        PolicyManager policyManager = new PolicyManager();
        //        return Ok(policyManager.UserSendSMS(userSMSEmailRequest));
        //    }
        //    else
        //    {
        //        return BadRequest(ModelState);
        //    }
        //}
    }
}

