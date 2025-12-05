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
    [Route("api/v1/UserLinkMaster")]
    public class UserLinkController : Controller
    {
        [HttpGet("getUserLinkData")]
        public ActionResult<UserLinkResponse> Get(GeneralRequest generalRequest)
        {
            if (ModelState.IsValid)
            {
                UserLinkManager userLinkManager = new UserLinkManager();
                return Ok(userLinkManager.GetUserLinkData(generalRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getFunctionEventDetails")]
        public ActionResult<UserLinkResponse> Get(int function_id, GeneralRequest generalRequest)
        {
            if (ModelState.IsValid)
            {
                UserLinkManager userLinkManager = new UserLinkManager();
                return Ok(userLinkManager.GetFunctionEventDetails(function_id, generalRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getFieldRangeDetails")]
        public ActionResult<UserLinkResponse> Get(int functionID, int fieldID, FirmRequest firmRequest, int flag)
        {
            if (ModelState.IsValid)
            {
                UserLinkManager userLinkManager = new UserLinkManager();
                return Ok(userLinkManager.GetFieldRangeDetails(functionID, fieldID, firmRequest, flag));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getUserLinkMasterData")]
        public ActionResult<UserLinkResponse> Get(int function_event_ID, GeneralRequest generalRequest, int notification_type)
        {
            if (ModelState.IsValid)
            {
                UserLinkManager userLinkManager = new UserLinkManager();
                return Ok(userLinkManager.GetUserLinkMasterData(function_event_ID, generalRequest, notification_type));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getUserLinkDtlData")]
        public ActionResult<UserLinkResponse> Get(int userLinkID, GeneralRequest generalRequest, string type)
        {
            if (ModelState.IsValid)
            {
                UserLinkManager userLinkManager = new UserLinkManager();
                return Ok(userLinkManager.GetUserLinkDtlData(userLinkID, generalRequest, type));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost]
        public ActionResult<UserLinkResponse> Post([FromBody]UserLinkRequest userLinkRequest)
        {
            if (ModelState.IsValid)
            {
                UserLinkManager userLinkManager = new UserLinkManager();
                return Ok(userLinkManager.AddUserLinkData(userLinkRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("UpdateUserLinkMaster")]
        public ActionResult<UserLinkResponse> Put([FromBody]UserLinkRequest userLinkRequest)
        {
            if (ModelState.IsValid)
            {
                UserLinkManager userLinkManager = new UserLinkManager();
                return Ok(userLinkManager.UpdateUserLinkData(userLinkRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}
