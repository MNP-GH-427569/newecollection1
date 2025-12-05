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
    [Route("api/v1/UserLink")]
    public class UserTypeLinkController : Controller
    {
        [HttpGet]
        public ActionResult<UserTypeLinkResponse> Get([FromQuery]GeneralRequest generalRequest)
        {
            if (ModelState.IsValid)
            {
                UserTypeLinkManager userTypeLinkManager = new UserTypeLinkManager();
                return Ok(userTypeLinkManager.GetUserTypeLinkData(generalRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getUserTypeLinkDetails")]
        public ActionResult<UserTypeLinkResponse> Get([FromQuery]TypeRequest typeRequest, GeneralRequest generalRequest)
        {
            if (ModelState.IsValid)
            {
                UserTypeLinkManager userTypeLinkManager = new UserTypeLinkManager();
                return Ok(userTypeLinkManager.GetUserTypeLinkDetails(typeRequest, generalRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getLinkDetails")]
        public ActionResult<UserTypeLinkResponse> Get(string userID, GeneralRequest generalRequest)
        {
            if (ModelState.IsValid)
            {
                UserTypeLinkManager userTypeLinkManager = new UserTypeLinkManager();
                return Ok(userTypeLinkManager.GetLinkDetails(userID, generalRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost]
        public ActionResult<UserTypeLinkResponse> Post([FromBody]UserTypeLinkRequest userTypeLinkRequest)
        {
            if (ModelState.IsValid)
            {
                UserTypeLinkManager userTypeLinkManager = new UserTypeLinkManager();
                return Ok(userTypeLinkManager.AddUserLinkData(userTypeLinkRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("UpdateUserLink")]
        public ActionResult<UserTypeLinkResponse> Put([FromBody]UserTypeLinkRequest userTypeLinkRequest)
        {
            if (ModelState.IsValid)
            {
                UserTypeLinkManager userTypeLinkManager = new UserTypeLinkManager();
                return Ok(userTypeLinkManager.UpdateUserLinkData(userTypeLinkRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("UpdateUserBranch")]
        public ActionResult<UserTypeLinkResponse> UpdateUserBranch([FromBody]UserBranchLinkRequest userBranchLinkRequest)
        {
            if (ModelState.IsValid)
            {
                UserTypeLinkManager userTypeLinkManager = new UserTypeLinkManager();
                return Ok(userTypeLinkManager.AddUserBranchData(userBranchLinkRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("UpdateUserBranchRequest")]
        public ActionResult<UserTypeLinkResponse> UpdateUserBranchRequest([FromBody]UserBranchLinkApprovalRequest userBranchLinkRequest)
        {
            if (ModelState.IsValid)
            {
                UserTypeLinkManager userTypeLinkManager = new UserTypeLinkManager();
                return Ok(userTypeLinkManager.UpdateUserBranchRequest(userBranchLinkRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getBranchesForCreditAllocation")]
        public ActionResult<BranchMasterResponse> getBranchesForCreditAllocation(string userID, GeneralRequest generalRequest)
        {
            if (ModelState.IsValid)
            {
                UserTypeLinkManager userTypeLinkManager = new UserTypeLinkManager();
                return Ok(userTypeLinkManager.getBranchesForCreditAllocation(userID, generalRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getrCreditAllocationRequestDetails")]
        public ActionResult<UserBranchLinkResponse> getrCreditAllocationRequestDetails(string userID, GeneralRequest generalRequest, string reqid)
        {
            if (ModelState.IsValid)
            {
                UserTypeLinkManager userTypeLinkManager = new UserTypeLinkManager();
                return Ok(userTypeLinkManager.getrCreditAllocationRequestDetails(userID, generalRequest, reqid));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getCreditAllocationRequestForApproval")]
        public ActionResult<UserBranchLinkResponse> getCreditAllocationRequestForApproval(GeneralRequest generalRequest)
        {
            if (ModelState.IsValid)
            {
                UserTypeLinkManager userTypeLinkManager = new UserTypeLinkManager();
                return Ok(userTypeLinkManager.getCreditAllocationRequestForApproval(generalRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPost("UserIDwiseBranchAllocation")]
        public ActionResult<UserTypeLinkResponse> UserwiseBranchAllocation([FromBody]UserBranchLinkRequest userBranchLinkRequest)
        {
            if (ModelState.IsValid)
            {
                UserTypeLinkManager userTypeLinkManager = new UserTypeLinkManager();
                return Ok(userTypeLinkManager.UserWiseBranchAllocation(userBranchLinkRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}
