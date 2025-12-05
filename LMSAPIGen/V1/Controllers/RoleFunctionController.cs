using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using LMSAPIGen.V1.Models.Request;
using LMSAPIGen.V1.Models.Response;
using LMSAPIGen.V1.Utilities;
using System;

namespace LMSAPIGen.V1.Controllers
{
    [TokenValidator]
    [Produces("application/json")]
    [Route("api/v1/RoleMenuMapping")]
    public class RoleFunctionController : Controller
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();
        EncryptedResponse nwresponse = new EncryptedResponse();
        [HttpGet("getRoleFunctions")]
        public ActionResult<RoleFunctionResponse> Get([FromQuery]GeneralRequest generalRequest)
        {
            if (ModelState.IsValid)
            {

                string firmid = generalUtility.DecryptPassword(generalRequest.FIRM_ID);
                string productid = generalUtility.DecryptPassword(generalRequest.PRODUCT_ID);


                string Uri = appConfiguration.BaseUrlGen + "v1/RoleMenuMapping/getRoleFunctions?FIRM_ID=" + Convert.ToInt32(firmid) + "&PRODUCT_ID=" + Convert.ToInt32(productid) + "";
                //RoleFunctionResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<RoleFunctionResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getMenuDetails")]
        public ActionResult<RoleFunctionResponse> Get(string role_id,GeneralRequest generalRequest)
        {
            if (ModelState.IsValid)
            {

                string role_id1 = generalUtility.DecryptPassword(role_id);
                string firmid = generalUtility.DecryptPassword(generalRequest.FIRM_ID);
                string productid = generalUtility.DecryptPassword(generalRequest.PRODUCT_ID);



                string Uri = appConfiguration.BaseUrlGen + "v1/RoleMenuMapping/getMenuDetails?role_id="+ Convert.ToInt32(role_id1) + "&FIRM_ID=" + Convert.ToInt32(firmid) + "&PRODUCT_ID=" + Convert.ToInt32(productid) + "";
                //RoleFunctionResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<RoleFunctionResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost]
        public ActionResult<RoleFunctionResponse> Post([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/RoleMenuMapping";
                //RoleFunctionResponse response = generalUtility.InvokePostHttpClient<RoleFunctionResponse, RoleFunctionRequest>(roleFunctionRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("UpdateRoleMenuMapping")]
        public ActionResult<RoleFunctionResponse> Put([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/RoleMenuMapping/UpdateRoleMenuMapping";
                //RoleFunctionResponse response = generalUtility.InvokePostHttpClient<RoleFunctionResponse, RoleFunctionRequest>(roleFunctionRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("DeleteRoleMenuMapping")]
        public ActionResult<RoleFunctionResponse> Patch([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/RoleMenuMapping/DeleteRoleMenuMapping";
                //RoleFunctionResponse response = generalUtility.InvokePostHttpClient<RoleFunctionResponse, RoleFunctionRequest>(roleFunctionRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpGet("getTabDetails")]
        public ActionResult<RoleFunctionResponse> GetTabDetails(TabControlRequest Request)
        {
            if (ModelState.IsValid)
            {

                string firmid = generalUtility.DecryptPassword(Request.FIRM_ID);
                string productid = generalUtility.DecryptPassword(Request.PRODUCT_ID);


                string Uri = appConfiguration.BaseUrlGen + "v1/RoleMenuMapping/getTabDetails?FIRM_ID=" + Convert.ToInt32(firmid) + "&PRODUCT_ID=" + Convert.ToInt32(productid) + "";
                //RoleFunctionResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<RoleFunctionResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getReportSectionDetails")]
        public ActionResult<RoleFunctionResponse> GetReportSectionDetails(ReportSectionRequest Request)
        {
            if (ModelState.IsValid)
            {

                string firmid = generalUtility.DecryptPassword(Request.FIRM_ID);
                string productid = generalUtility.DecryptPassword(Request.PRODUCT_ID);


                string Uri = appConfiguration.BaseUrlGen + "v1/RoleMenuMapping/getReportSectionDetails?FIRM_ID=" + Convert.ToInt32(firmid) + "&PRODUCT_ID=" + Convert.ToInt32(productid) + "";
                //RoleFunctionResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<RoleFunctionResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}
