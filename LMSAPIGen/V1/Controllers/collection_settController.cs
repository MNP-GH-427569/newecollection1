using LMSAPIGen.V1.Models.Request;
using LMSAPIGen.V1.Models.Response;
using LMSAPIGen.V1.Utilities;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPIGen.V1.Controllers
{
    [TokenValidator]
    [Route("api/v1/collection_sett")]
    [ApiController]
    public class collection_settController : Controller
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();

        [HttpGet("getLoanDetail_sett")]
        public ActionResult<LoanDetailsResponse> Getdtl([FromQuery]LoanGetDataRequest loanGetDataRequest)
        {
            EncryptedResponse nwresponse = new EncryptedResponse();
            if (ModelState.IsValid)
            {
                string firmid = generalUtility.DecryptPassword(loanGetDataRequest.FIRM_ID);
                string productid = generalUtility.DecryptPassword(loanGetDataRequest.Product_ID);
                string loanid = generalUtility.DecryptPassword(loanGetDataRequest.LOAN_ID);
                string typeid = generalUtility.DecryptPassword(loanGetDataRequest.TYPE_ID);
                string valueDt1 = generalUtility.DecryptPassword(loanGetDataRequest.valueDt);
                string Uri = appConfiguration.BaseUrlGen + "v1/collection_sett/getLoanDetail_sett?FIRM_ID=" + Convert.ToInt32(firmid) + "&PRODUCT_ID=" + Convert.ToInt32(productid) + "&LOAN_ID=" + loanid + "&TYPE_ID=" + Convert.ToInt32(typeid) + "&valueDt=" + valueDt1;
                //LoanDetailsResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<LoanDetailsResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getInstDetails_sett")]
        public ActionResult<InstallmentDtlResponse> Get([FromQuery]CustomerGetRequest customerGetRequest)
        {
            EncryptedResponse nwresponse = new EncryptedResponse();
            if (ModelState.IsValid)
            {
                string loginid = generalUtility.DecryptPassword(customerGetRequest.LOGIN_ID);
                string Uri = appConfiguration.BaseUrlGen + "v1/collection_sett/getInstDetails_sett?LOGIN_ID=" + loginid + "&PRODUCT_ID=" + "";
                //InstallmentDtlResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<InstallmentDtlResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost]
        public ActionResult<InstCollectionResponse> Post([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/collection_sett";
                //CollectionResponse response = generalUtility.InvokePostHttpClient<CollectionResponse, CollectionRequest>(collectionRequest, Uri);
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
