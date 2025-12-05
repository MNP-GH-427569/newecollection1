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
        [Route("api/v1/Role")]
        public class RoleController : Controller
        {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();
        EncryptedResponse nwresponse = new EncryptedResponse();
        [HttpGet("getRoles")]
            public ActionResult<RoleResponse> Get(string flag,GeneralRequest generalRequest)
            {
                if (ModelState.IsValid)
                {

                string flag1 = generalUtility.DecryptPassword(flag);
                string firmid = generalUtility.DecryptPassword(generalRequest.FIRM_ID);
                string productid = generalUtility.DecryptPassword(generalRequest.PRODUCT_ID);


                string Uri = appConfiguration.BaseUrlGen + "v1/Role/getRoles?flag=" + Convert.ToInt32(flag1) + "&FIRM_ID=" + Convert.ToInt32(firmid) + "&PRODUCT_ID=" + Convert.ToInt32(productid) + "";
                //RoleResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<RoleResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
                }
                else
                {
                    return BadRequest(ModelState);
                }
            }
            [HttpPost]
            public ActionResult<RoleResponse> Post([FromBody]EncryptedRequest Request)
            {
                if (ModelState.IsValid)
                {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/Role";
                //RoleResponse response = generalUtility.InvokePostHttpClient<RoleResponse, RoleRequest>(roleRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
                else
                {
                    return BadRequest(ModelState);
                }
            }
        [HttpPost("UpdateRole")]
        public ActionResult<RoleResponse> Put([FromBody]EncryptedRequest Request)
            {
                if (ModelState.IsValid)
                {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/Role/UpdateRole";
                //RoleResponse response = generalUtility.InvokePostHttpClient<RoleResponse, RoleRequest>(roleRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
                else
                {
                    return BadRequest(ModelState);
                }
            }
        [HttpPost("DeleteRole")]
        public ActionResult<RoleResponse> Patch([FromBody]EncryptedRequest Request)
            {
                if (ModelState.IsValid)
                {
                   string str = Request.inputdata;
                   string Uri = appConfiguration.BaseUrlGen + "v1/Role/DeleteRole";
                //RoleResponse response = generalUtility.InvokePostHttpClient<RoleResponse, RoleRequest>(roleRequest, Uri);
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
