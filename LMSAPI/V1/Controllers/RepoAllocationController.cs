using LMSAPI.V1.BLL;
using LMSAPI.V1.Models.Request;
using LMSAPI.V1.Models.Response;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPI.V1.Controllers
{
    [Produces("application/json")]
    [Route("api/v1/RepoAllocation")]
    public class RepoAllocationController : Controller
    {
        [HttpPost("GetData")]
        public ActionResult<RepoAllocationResponse> Get([FromBody]RepoAllocationRequest Request)
        {
            if (ModelState.IsValid)
            {
                RepoAllocationManager Manager = new RepoAllocationManager();
                return Ok(Manager.GetLoanClassificationDetails(Request));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("GetEmpData")]
        public ActionResult<RepoEmpResponse> GetData([FromBody]Repo_empcode_Request Request)
        {
            if (ModelState.IsValid)
            {
                RepoAllocationManager Manager = new RepoAllocationManager();
                return Ok(Manager.GetData(Request));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("RepoRequest")]
        public ActionResult<RepoResponse> AddData([FromBody]RepoRequest Request)
        {
            if (ModelState.IsValid)
            {
                RepoAllocationManager Manager = new RepoAllocationManager();
                return Ok(Manager.add_data(Request));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("RepoApprove")]
        public ActionResult<RepoApproveResponse> AddData1([FromBody]RepoapproveRequest Request)
        {
            if (ModelState.IsValid)
            {
                RepoAllocationManager Manager = new RepoAllocationManager();
                return Ok(Manager.add_approve(Request));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }


        [HttpPost("Approveget")]
        public ActionResult<RepoResponse> Approveget([FromBody]ApprovegetRequest Request)
        {
            if (ModelState.IsValid)
            {
                RepoAllocationManager Manager = new RepoAllocationManager();
                return Ok(Manager.Approveget(Request));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPost("Reallocation")]
        public ActionResult<ReallocateResponse> reallocation([FromBody]ReallocationRequest Request)
        {
            if (ModelState.IsValid)
            {
                RepoAllocationManager Manager = new RepoAllocationManager();
                return Ok(Manager.reallocation(Request));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("reportget")]
        public ActionResult<ReportgetResponse> reportget([FromBody]ReportgetRequest Request)
        {
            if (ModelState.IsValid)
            {
                RepoAllocationManager Manager = new RepoAllocationManager();
                return Ok(Manager.reportget(Request));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPost("add_user")]
        public ActionResult<ReallocateResponse> add_user([FromBody]AdduserRequest Request)
        {
            if (ModelState.IsValid)
            {
                RepoAllocationManager Manager = new RepoAllocationManager();
                return Ok(Manager.add_user(Request));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("Reallocationget")]
        public ActionResult<RepoResponse> Reallocationget([FromBody]ReallocationgetRequest Request)
        {
            if (ModelState.IsValid)
            {
                RepoAllocationManager Manager = new RepoAllocationManager();
                return Ok(Manager.Reallocationget(Request));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPost("productlist")]
        public ActionResult<productlistResponse> productlist([FromBody]productlistRequest Request)
        {
            if (ModelState.IsValid)
            {
                RepoAllocationManager Manager = new RepoAllocationManager();
                return Ok(Manager.productlist(Request));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }


    }
}

