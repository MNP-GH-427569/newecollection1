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
    [Route("api/v1/DeviationApprovalLink")]
    public class DeviationApprovalLinkController : Controller
    {
        [HttpGet("getDeviationApprovalData")]
        public ActionResult<DeviationApprovalPerResponse> Get(GeneralRequest generalRequest)
        {
            if (ModelState.IsValid)
            {
                DeviationApprovalLinkManager deviationApprovalLinkManager = new DeviationApprovalLinkManager();
                return Ok(deviationApprovalLinkManager.GetDeviationApprovalData(generalRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getDeviationApprDtlData")]
        public ActionResult<DeviationApprovalPerResponse> Get(int policyID, string approvalLevel, GeneralRequest generalRequest)
        {
            if (ModelState.IsValid)
            {
                DeviationApprovalLinkManager deviationApprovalLinkManager = new DeviationApprovalLinkManager();
                return Ok(deviationApprovalLinkManager.GetDeviationApprDtlData(policyID, approvalLevel, generalRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getDeviationAssigneeData")]
        public ActionResult<DeviationApprovalPerResponse> GetDeviationAssigneeData(int policyID, string approvalLevel, GeneralRequest _generalRequest)
        {
            if (ModelState.IsValid)
            {
                DeviationApprovalLinkManager deviationApprovalLinkManager = new DeviationApprovalLinkManager();
                return Ok(deviationApprovalLinkManager.GetDeviationAssigneeData(policyID, approvalLevel, _generalRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost]
        public ActionResult<DeviationApprovalPerResponse> Post([FromBody]DeviationApprovalPerRequest deviationApprovalPerRequest)
        {
            if (ModelState.IsValid)
            {
                DeviationApprovalLinkManager deviationApprovalLinkManager = new DeviationApprovalLinkManager();
                return Ok(deviationApprovalLinkManager.AddDeviationApprLinkData(deviationApprovalPerRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("UpdateDeviationApprLinkData")]
        public ActionResult<DeviationApprovalPerResponse> Put([FromBody]DeviationApprovalPerRequest deviationApprovalPerRequest)
        {
            if (ModelState.IsValid)
            {
                DeviationApprovalLinkManager deviationApprovalLinkManager = new DeviationApprovalLinkManager();
                return Ok(deviationApprovalLinkManager.UpdateDeviationApprLinkData(deviationApprovalPerRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}
