using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using LMSAPIGen.V1.Models.Response;
using LMSAPIGen.V1.Models.Properties;
using LMSAPIGen.V1.Models.Request;
using LMSAPIGen.V1.Utilities;

namespace LMSAPIGen.V1.Controllers
{
    [TokenValidator]
    [Produces("application/json")]
    [Route("api/v1/EmploymentDetails")]
    public class EmploymentDetailsController:Controller
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();
        //[HttpGet]
        //public ActionResult<OccupationMasterResponse> GetEmp([FromQuery]FirmRequest firmRequest, int flag)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        OccupationManager occupationManager = new OccupationManager();
        //        return Ok(occupationManager.GetOccupationData(firmRequest, flag));
        //    }
        //    else
        //    {
        //        return BadRequest(ModelState);
        //    }
        //}
        [HttpPost]
        public ActionResult<OccupationMasterResponse> Post([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/EmploymentDetails";
                //OccupationMasterResponse response = generalUtility.InvokePostHttpClient<OccupationMasterResponse, EmploymentDetailsRequest>(empdetailsRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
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
