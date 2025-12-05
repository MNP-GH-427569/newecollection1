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
    [Route("api/v1/NOCUpdate")]
    [ApiController]
    public class NOCController : Controller
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();
        EncryptedResponse nwresponse = new EncryptedResponse();
        [HttpPost]
        public ActionResult<NOCResponse> Post([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/NOCUpdate";
                //NOCResponse response = generalUtility.InvokePostHttpClient<NOCResponse, NOCRequest>(nOCRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getLoanData")]
        public ActionResult<InstCollectionResponse> Get([FromQuery]LoanSearchRequest loanSearchRequest)
        {
            if (ModelState.IsValid)
            {
                string searchtype = generalUtility.DecryptPassword(loanSearchRequest.SEARCH_TYPE);
                string searchdata = generalUtility.DecryptPassword(loanSearchRequest.SEARCH_DATA);
                string firmid = generalUtility.DecryptPassword(loanSearchRequest.FIRM_ID);
                string productid = generalUtility.DecryptPassword(loanSearchRequest.PRODUCT_ID);
                int firmid1 = Convert.ToInt32(firmid);
                int productid1 = Convert.ToInt32(productid);
                string Uri = appConfiguration.BaseUrlGen + "v1/NOCUpdate/getLoanData?SEARCH_TYPE=" + searchtype + "&SEARCH_DATA=" + searchdata + "&FIRM_ID=" + firmid1 + "&PRODUCT_ID=" + productid1 + "";
                //InstCollectionResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<InstCollectionResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpGet("CheckLoanExistsForInventoryID")]
        public ActionResult<NOCResponse> Get(string inventoryID)
        {
            if (ModelState.IsValid)
            {
                string inventoryID1 = generalUtility.DecryptPassword(inventoryID);
                string Uri = appConfiguration.BaseUrlGen + "v1/NOCUpdate/CheckLoanExistsForInventoryID?inventoryID=" + inventoryID1 + "";
                //NOCResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<NOCResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getNOCCount")]
        public ActionResult<NOCResponse> GetNOCCount(string loanID,string user_id)
        {
            if (ModelState.IsValid)
            {
                string loanID1 = generalUtility.DecryptPassword(loanID);
                string user = generalUtility.DecryptPassword(user_id);

                string Uri = appConfiguration.BaseUrlGen + "v1/NOCUpdate/getNOCCount?loanID=" + loanID1 + "&user_id="+user+"";
                //NOCResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<NOCResponse>(Uri, null);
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
