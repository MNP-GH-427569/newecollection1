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
    [Route("api/v1/UserMaster")]
    public class UserController : Controller
    {
        [HttpGet("getUserData")]
        public ActionResult<UserMasterResponse> Get(int flag, GeneralRequest generalRequest)
        {
            if (ModelState.IsValid)
            {
                UserManager userManager = new UserManager();
                return Ok(userManager.GetUserData(flag, generalRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getUserRoleDetails")]
        public ActionResult<UserMasterResponse> Get(int user_id, int productId)
        {
            if (ModelState.IsValid)
            {
                UserManager userManager = new UserManager();
                return Ok(userManager.GetUserRoleDetails(user_id, productId));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getCategory")]
        public ActionResult<UserCategoryResponse> GetCategory()
        {
            if (ModelState.IsValid)
            {
                UserManager userManager = new UserManager();
                return Ok(userManager.GetCategory());
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpGet("getCategoryDetails")]
        public ActionResult<UserCategoryResponse> GetCategoryDetails(UserCategoryRequest Request)
        {
            if (ModelState.IsValid)
            {
                UserManager userManager = new UserManager();
                return Ok(userManager.GetCategoryDetails(Request));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost]
        public ActionResult<UserMasterResponse> Post([FromBody]UserMasterRequest userMasterRequest)
        {
            if (ModelState.IsValid)
            {
                UserManager userManager = new UserManager();
                return Ok(userManager.AddUserData(userMasterRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("UpdateUserMaster")]
        public ActionResult<UserMasterResponse> Put([FromBody]UserMasterRequest userMasterRequest)
        {
            if (ModelState.IsValid)
            {
                UserManager userManager = new UserManager();
                return Ok(userManager.UpdateUserData(userMasterRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("DeleteUserMaster")]
        public ActionResult<UserMasterResponse> Patch([FromBody]UserMasterRequest userMasterRequest)
        {
            if (ModelState.IsValid)
            {
                UserManager userManager = new UserManager();
                return Ok(userManager.DeleteUserData(userMasterRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getUserid")]
        public ActionResult<UserMasterResponse1> Getz(UserMasterRequest1 userMasterRequest)
        {
            if (ModelState.IsValid)
            {
                UserManager userManager = new UserManager();
                return Ok(userManager.GetUserDataz(userMasterRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}
