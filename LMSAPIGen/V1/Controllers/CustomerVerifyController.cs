using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using LMSAPIGen.V1.Models.Properties;
using LMSAPIGen.V1.Models.Request;
using LMSAPIGen.V1.Models.Response;
using LMSAPIGen.V1.Utilities;
using System;

namespace LMSAPIGen.V1.Controllers
{
    [TokenValidator]
    [Produces("application/json")]
    [Route("api/v1/CustomerVerify")]
    public class CustomerVerifyController : ControllerBase
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();
        EncryptedResponse nwresponse = new EncryptedResponse();
        [HttpPost("AddCustomerMatchData")]
        public ActionResult<CustomerVerifyResponse> Post([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/CustomerVerify/AddCustomerMatchData";
                //CustomerVerifyResponse response = generalUtility.InvokePostHttpClient<CustomerVerifyResponse, CustomerVerifyDataRequest>(customerRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("GetCustomerData")]
        public ActionResult<CustomerResponse> Get()
        {
            if (ModelState.IsValid)
            {
                string Uri = appConfiguration.BaseUrlGen + "v1/CustomerVerify/GetCustomerData";
                //CustomerResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<CustomerResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("UpdateCustomer")]
        public ActionResult<CustomerUpdateResponse> Put([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/CustomerVerify/UpdateCustomer";
                //CustomerUpdateResponse response = generalUtility.InvokePostHttpClient<CustomerUpdateResponse, CustomerUpdateRequest>(objCustomerReq, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("CustomerReport")]
        public ActionResult<CustomerReportResponse> Get(CustomerReportRequest objReq)
        {
            if (ModelState.IsValid)
            {
                string Approve1 = generalUtility.DecryptPassword(objReq.Approve);
                string Reject1 = generalUtility.DecryptPassword(objReq.Reject);
                string Pending1 = generalUtility.DecryptPassword(objReq.Pending);
                string AllData1 = generalUtility.DecryptPassword(objReq.AllData);
                string fromdate = generalUtility.DecryptPassword(objReq.From_Date);
                string todate = generalUtility.DecryptPassword(objReq.To_Date);
                Boolean Approve2 = Convert.ToBoolean(Approve1);
                Boolean Reject2 = Convert.ToBoolean(Reject1);
                Boolean Pending2 = Convert.ToBoolean(Pending1);
                Boolean AllData2 = Convert.ToBoolean(AllData1);
                string Uri = appConfiguration.BaseUrlGen + "v1/CustomerVerify/CustomerReport?Approve=" + Approve2 + "&Reject=" + Reject2 + "&Pending=" + Pending2 + "&AllData=" + AllData2 + "&From_Date=" + fromdate + "&To_Date=" + todate + "";
                //CustomerReportResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<CustomerReportResponse>(Uri, null);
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
