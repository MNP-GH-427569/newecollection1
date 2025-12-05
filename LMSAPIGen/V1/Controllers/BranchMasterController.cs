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
    [Route("api/v1/Branches")]
    [ApiController]
    public class BranchMasterController : Controller
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();
        [HttpGet]
        public ActionResult<BranchMasterResponse> Get([FromQuery]FirmRequest firmRequest, string flag, string stateID)
        {
            EncryptedResponse nwresponse = new EncryptedResponse();
            if (ModelState.IsValid)
            {
                string firmid = generalUtility.DecryptPassword(firmRequest.FIRM_ID);
                string flag1 = generalUtility.DecryptPassword(flag);
                string stateID1 = generalUtility.DecryptPassword(stateID);
                string Uri = appConfiguration.BaseUrlGen + "v1/Branches?FIRM_ID=" + Convert.ToInt32(firmid) + "&flag=" + Convert.ToInt32(flag1) + "&stateID=" + Convert.ToInt32(stateID1) + "";
                //BranchMasterResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<BranchMasterResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);

                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getBranchData")]
        public ActionResult<BranchMasterResponse> Get([FromQuery]FirmRequest firmRequest, string flag)
        {
            EncryptedResponse nwresponse = new EncryptedResponse();
            if (ModelState.IsValid)
            {
                string firmid = generalUtility.DecryptPassword(firmRequest.FIRM_ID);
                string flag1 = generalUtility.DecryptPassword(flag);
                string Uri = appConfiguration.BaseUrlGen + "v1/Branches/getBranchData?FIRM_ID=" + Convert.ToInt32(firmid) + "&flag=" + Convert.ToInt32(flag1) + "";
                //BranchMasterResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<BranchMasterResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getUserBranchData")]
        public ActionResult<BranchMasterResponse> Get([FromQuery]GeneralRequest generalRequest, string empCode)
        {
            EncryptedResponse nwresponse = new EncryptedResponse();
            if (ModelState.IsValid)
            {
                string firmid = generalUtility.DecryptPassword(generalRequest.FIRM_ID);
                string productid = generalUtility.DecryptPassword(generalRequest.PRODUCT_ID);
                string empCode1 = generalUtility.DecryptPassword(empCode);
                string Uri = appConfiguration.BaseUrlGen + "v1/Branches/getUserBranchData?FIRM_ID=" + Convert.ToInt32(firmid) + "&PRODUCT_ID=" + Convert.ToInt32(productid) + "&empCode=" + empCode1 + "";
                //BranchMasterResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<BranchMasterResponse>(Uri, null);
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

