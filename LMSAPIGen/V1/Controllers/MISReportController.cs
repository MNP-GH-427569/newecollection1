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
    [Route("api/v1/MISReports")]
    public class MISReportController : Controller
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();
        EncryptedResponse nwresponse = new EncryptedResponse();
        [HttpGet("getLoanCollStateList")]
        public ActionResult<LoanCollectionResponse> Get([FromQuery]DateRequest dateRequest)
        {
            if (ModelState.IsValid)
            {
                string firmid = generalUtility.DecryptPassword(dateRequest.FIRM_ID);
                string productid = generalUtility.DecryptPassword(dateRequest.PRODUCT_ID);
                string fromdt = generalUtility.DecryptPassword(dateRequest.FROM_DT);
                string todt = generalUtility.DecryptPassword(dateRequest.TO_DT);
                int firmid1 = Convert.ToInt32(firmid);
                int productid1 = Convert.ToInt32(productid);
                DateTime fromdt1 = Convert.ToDateTime(fromdt);
                DateTime todt1 = Convert.ToDateTime(todt);
                string Uri = appConfiguration.BaseUrlGen + "v1/MISReports/getLoanCollStateList?FIRM_ID=" + firmid1 + "&PRODUCT_ID=" + productid1 + "&FROM_DT=" + fromdt1 + "&TO_DT=" + todt1 + "";
                //LoanCollectionResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<LoanCollectionResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

       [HttpGet("getLoanCollBranchList")]
        public ActionResult<LoanCollectionResponse> Get([FromQuery]DateRequest dateRequest,string stateID)
        {
            if (ModelState.IsValid)
            {
                string firmid = generalUtility.DecryptPassword(dateRequest.FIRM_ID);
                string productid = generalUtility.DecryptPassword(dateRequest.PRODUCT_ID);
                string fromdt = generalUtility.DecryptPassword(dateRequest.FROM_DT);
                string todt = generalUtility.DecryptPassword(dateRequest.TO_DT);
                string stateID1 = generalUtility.DecryptPassword(stateID);
                int firmid1 = Convert.ToInt32(firmid);
                int productid1 = Convert.ToInt32(productid);
                DateTime fromdt1 = Convert.ToDateTime(fromdt);
                DateTime todt1 = Convert.ToDateTime(todt);
                int stateID2 = Convert.ToInt32(stateID1);
                string Uri = appConfiguration.BaseUrlGen + "v1/MISReports/getLoanCollBranchList?FIRM_ID=" + firmid1 + "&PRODUCT_ID=" + productid1 + "&FROM_DT=" + fromdt1 + "&TO_DT=" + todt1 + "&stateID="+ stateID2 + "";
                //LoanCollectionResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<LoanCollectionResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getLoanCollList")]
        public ActionResult<LoanCollectionResponse> Get([FromQuery]DateRequest dateRequest, string branchID, int optionId = 1)
        {
            if (ModelState.IsValid)
            {
                string firmid = generalUtility.DecryptPassword(dateRequest.FIRM_ID);
                string productid = generalUtility.DecryptPassword(dateRequest.PRODUCT_ID);
                string fromdt = generalUtility.DecryptPassword(dateRequest.FROM_DT);
                string todt = generalUtility.DecryptPassword(dateRequest.TO_DT);
                string branchID1 = generalUtility.DecryptPassword(branchID);
                int firmid1 = Convert.ToInt32(firmid);
                int productid1 = Convert.ToInt32(productid);
                DateTime fromdt1 = Convert.ToDateTime(fromdt);
                DateTime todt1 = Convert.ToDateTime(todt);
                int branchID2 = Convert.ToInt32(branchID1);
                string Uri = appConfiguration.BaseUrlGen + "v1/MISReports/getLoanCollList?FIRM_ID=" + firmid1 + "&PRODUCT_ID=" + productid1 + "&FROM_DT=" + fromdt1 + "&TO_DT=" + todt1 + "&branchID=" + branchID2 + "&optionId="+ optionId+"";
                //LoanCollectionResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<LoanCollectionResponse>(Uri, null);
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

