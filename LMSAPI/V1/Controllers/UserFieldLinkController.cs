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
    [Route("api/v1/UserFieldLinkMaster")]
    public class UserFieldLinkController : Controller
    {
        [HttpGet("getUserFieldLinkData")]
        public ActionResult<UserFieldLinkResponse> Get(GeneralRequest generalRequest)
        {
            if (ModelState.IsValid)
            {
                UserFieldLinkManager userFieldLinkManager = new UserFieldLinkManager();
                return Ok(userFieldLinkManager.GetUserFieldLinkData(generalRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getFunctionEventDetails")]
        public ActionResult<UserFieldLinkResponse> Get(int function_id, GeneralRequest generalRequest)
        {
            if (ModelState.IsValid)
            {
                UserFieldLinkManager userFieldLinkManager = new UserFieldLinkManager();
                return Ok(userFieldLinkManager.GetFunctionEventDetails(function_id, generalRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getFieldRangeDetails")]
        public ActionResult<UserFieldLinkResponse> Get(int functionID,int fieldID, FirmRequest firmRequest, int flag)
        {
            if (ModelState.IsValid)
            {
                UserFieldLinkManager userFieldLinkManager = new UserFieldLinkManager();
                return Ok(userFieldLinkManager.GetFieldRangeDetails(functionID,fieldID, firmRequest, flag));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getUserFieldLinkMasterData")]
        public ActionResult<UserFieldLinkResponse> Get(int function_event_ID, GeneralRequest generalRequest,int flag)
        {
            if (ModelState.IsValid)
            {
                UserFieldLinkManager userFieldLinkManager = new UserFieldLinkManager();
                return Ok(userFieldLinkManager.GetUserFieldLinkMasterData(function_event_ID, generalRequest, flag));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getUserFieldLinkDtlData")]
        public ActionResult<UserFieldLinkResponse> Get(int userLinkID, GeneralRequest generalRequest, string type)
        {
            if (ModelState.IsValid)
            {
                UserFieldLinkManager userFieldLinkManager = new UserFieldLinkManager();
                return Ok(userFieldLinkManager.GetUserFieldLinkDtlData(userLinkID, generalRequest, type));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost]
        public ActionResult<UserFieldLinkResponse> Post([FromBody]UserFieldLinkRequest userFieldLinkRequest)
        {
            if (ModelState.IsValid)
            {
                UserFieldLinkManager userFieldLinkManager = new UserFieldLinkManager();
                return Ok(userFieldLinkManager.AddUserFieldLinkData(userFieldLinkRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("UpdateUserFieldLinkMaster")]
        public ActionResult<UserFieldLinkResponse> Put([FromBody]UserFieldLinkRequest userFieldLinkRequest)
        {
            if (ModelState.IsValid)
            {
                UserFieldLinkManager userFieldLinkManager = new UserFieldLinkManager();
                return Ok(userFieldLinkManager.UpdateUserFieldLinkData(userFieldLinkRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }       
    }
}
