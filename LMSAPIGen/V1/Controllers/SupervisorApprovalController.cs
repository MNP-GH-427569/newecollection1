using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using LMSAPIGen.V1.Models.Response;
using LMSAPIGen.V1.Models.Properties;
using LMSAPIGen.V1.Models.Request;
using LMSAPIGen.V1.Utilities;
using System;

namespace LMSAPIGen.V1.Controllers
{
    [TokenValidator]
    [Produces("application/json")]
    [Route("api/v1/SupervisorApproval")]
    public class SupervisorApprovalController : Controller
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();
        EncryptedResponse nwresponse = new EncryptedResponse();


        [HttpGet("getEmployeeData")]
        public ActionResult<SupervisorApprovalResponse> Get([FromQuery]EmployeeDataRequest employeeDataRequest)
        {
            if (ModelState.IsValid)
            {


                string SUPERVISOR_ID1 = generalUtility.DecryptPassword(employeeDataRequest.SUPERVISOR_ID );


                string Uri = appConfiguration.BaseUrlGen + "v1/SupervisorApproval/getEmployeeData?SUPERVISOR_ID=" + SUPERVISOR_ID1   + "";
                //SupervisorApprovalResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<SupervisorApprovalResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        
        [HttpPost]
        public ActionResult<SupervisorApprovalResponse> Post([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/SupervisorApproval";
                //SupervisorApprovalResponse response = generalUtility.InvokePostHttpClient<SupervisorApprovalResponse, SupervisorApprovalRequest>(supervisorApprovalRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }      
    }
}
