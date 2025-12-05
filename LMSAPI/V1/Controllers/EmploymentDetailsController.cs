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
    [Route("api/v1/EmploymentDetails")]
    public class EmploymentDetailsController : Controller
    {
        [HttpGet]
        public ActionResult<OccupationMasterResponse> GetEmp([FromQuery]FirmRequest firmRequest, int flag)
        {
            if (ModelState.IsValid)
            {
                OccupationManager occupationManager = new OccupationManager();
                return Ok(occupationManager.GetOccupationData(firmRequest, flag));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost]
        public ActionResult<OccupationMasterResponse> Post([FromBody]EmploymentDetailsRequest empdetailsRequest)
        {
            if (ModelState.IsValid)
            {
                EmploymentDetailsManager empdtlManager = new EmploymentDetailsManager();
                return Ok(empdtlManager.AddEmploymentData(empdetailsRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        //[HttpPost("UpdateOccupation")]
        //public ActionResult<OccupationMasterResponse> Put([FromBody]OccupationMasterRequest occupationMasterRequest)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        OccupationManager occupationManager = new OccupationManager();
        //        return Ok(occupationManager.UpdateOccupationData(occupationMasterRequest));
        //    }
        //    else
        //    {
        //        return BadRequest(ModelState);
        //    }
        //}
        //[HttpPost("DeleteOccupation")]
        //public ActionResult<OccupationMasterResponse> Patch([FromBody]OccupationMasterRequest occupationMasterRequest)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        OccupationManager occupationManager = new OccupationManager();
        //        return Ok(occupationManager.DeleteOccupationData(occupationMasterRequest));
        //    }
        //    else
        //    {
        //        return BadRequest(ModelState);
        //    }
        //}
    }
}
