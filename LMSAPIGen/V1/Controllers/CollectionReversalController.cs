using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LMSAPIGen.V1.Models.Request;
using LMSAPIGen.V1.Models.Response;
using LMSAPIGen.V1.Utilities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LMSAPIGen.V1.Controllers
{
    [TokenValidator]
    [Produces("application/json")]
    [Route("api/v1/CollectionReversal")]
    public class CollectionReversalController : Controller
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();
        EncryptedResponse nwresponse = new EncryptedResponse();
        [HttpGet("getCollectionData")]
        public ActionResult<CollectionDataResponse> Get([FromQuery]LoanDataRequest loanDataRequest)
        {
            if (ModelState.IsValid)
            {
                string loanid = generalUtility.DecryptPassword(loanDataRequest.Loan_ID);
                string firmid = generalUtility.DecryptPassword(loanDataRequest.FIRM_ID);
                string productid = generalUtility.DecryptPassword(loanDataRequest.Product_ID);
                string branchid = generalUtility.DecryptPassword(loanDataRequest.BRANCH_ID);
                int firmid1 = Convert.ToInt32(firmid);
                int productid1 = Convert.ToInt32(productid);
                int branchid1 = Convert.ToInt32(branchid);
                string Uri = appConfiguration.BaseUrlGen + "v1/CollectionReversal/getCollectionData?Loan_ID=" + loanid + "&FIRM_ID=" + firmid1 + "&Product_ID=" + productid1 + "&Branch_id=" + branchid1 + "";
                //CollectionDataResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<CollectionDataResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost]
        public ActionResult<CollectionReversalResponse> Post([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/CollectionReversal";
                //CollectionReversalResponse response = generalUtility.InvokePostHttpClient<CollectionReversalResponse, CollectionReversalRequest>(collectionReversalRequest, Uri);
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
