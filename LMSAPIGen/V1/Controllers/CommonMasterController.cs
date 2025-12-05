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
    [Route("api/v1/CommonMaster")]
    [ApiController]
    public class CommonMasterController : Controller
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();
        EncryptedResponse nwresponse = new EncryptedResponse();
        [HttpGet]
        public ActionResult<CommonMasterReponse> Get([FromQuery]CommonMasterRequest commonMasterRequest)
        {
            if (ModelState.IsValid)
            {
                string firmid = generalUtility.DecryptPassword(commonMasterRequest.FIRM_ID);
                string commondatatypeid = generalUtility.DecryptPassword(commonMasterRequest.COMMON_DATA_TYPE_ID);
                string productid = generalUtility.DecryptPassword(commonMasterRequest.PRODUCT_ID);
                int firmid1 = Convert.ToInt32(firmid);
                int commondatatypeid1 = Convert.ToInt32(commondatatypeid);
                int productid1 = Convert.ToInt32(productid);
                string Uri = appConfiguration.BaseUrlGen + "v1/CommonMaster?FIRM_ID=" + firmid1 + "&COMMON_DATA_TYPE_ID=" + commondatatypeid1 + "&PRODUCT_ID=" + productid1 + " ";
                //CommonMasterReponse response = generalUtility.InvokeGetHttpClientWithoutRequest<CommonMasterReponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);

                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getFunctionEventAccessData")]
        public ActionResult<FunctionEventAccessResponse> Get([FromQuery]FirmRequest firmRequest, string eventID, string empCode)
        {
            if (ModelState.IsValid)
            {
                string firmid = generalUtility.DecryptPassword(firmRequest.FIRM_ID);
                string event_ID = generalUtility.DecryptPassword(eventID);
                string emp_Code = generalUtility.DecryptPassword(empCode);
                int firmid1 = Convert.ToInt32(firmid);
                int event_ID1 = Convert.ToInt32(event_ID);
                string Uri = appConfiguration.BaseUrlGen + "v1/CommonMaster/getFunctionEventAccessData?FIRM_ID=" + firmid1 + "&eventID=" + event_ID1 + "&empCode=" + emp_Code + "";
                //FunctionEventAccessResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<FunctionEventAccessResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getFormData")]
        public ActionResult<FunctionEventAccessResponse> Get([FromQuery]GeneralRequest generalRequest)
        {
            if (ModelState.IsValid)
            {
                string firmid = generalUtility.DecryptPassword(generalRequest.FIRM_ID);
                string productid = generalUtility.DecryptPassword(generalRequest.PRODUCT_ID);
                int firmid1 = Convert.ToInt32(firmid);
                int productid1 = Convert.ToInt32(productid);
                string Uri = appConfiguration.BaseUrlGen + "v1/CommonMaster/getFormData?FIRM_ID=" + firmid1 + "&PRODUCT_ID=" + productid1 + "";
                //FunctionEventAccessResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<FunctionEventAccessResponse>(Uri, null);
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
