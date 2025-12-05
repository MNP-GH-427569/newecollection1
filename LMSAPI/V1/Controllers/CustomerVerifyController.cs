using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using LMSAPI.V1.BLL;
using LMSAPI.V1.Models.Response;
using LMSAPI.V1.Models.Properties;
using LMSAPI.V1.Models.Request;

namespace LMSAPI.V1.Controllers
{
    [Produces("application/json")]
    [Route("api/v1/CustomerVerify")]
    public class CustomerVerifyController : Controller
    {
        //to add customer verify data
        [HttpPost("AddCustomerMatchData")]
        public ActionResult<CustomerVerifyResponse> Post([FromBody]CustomerVerifyDataRequest objCustomerReq)
        {
            if (ModelState.IsValid)
            {
                CustomerVerifyManager objcustomerManager = new CustomerVerifyManager();
                return Ok(objcustomerManager.AddCustomerVerifyDetails(objCustomerReq));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        //get customer data to verify
        [HttpGet("GetCustomerData")]
        public ActionResult<CustomerResponse> Get()
        {
            if (ModelState.IsValid)
            {
                CustomerVerifyManager objcustomerManager = new CustomerVerifyManager();
                return Ok(objcustomerManager.getCustomerDetails());
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        // to update verify/reject the customer
        [HttpPost("UpdateCustomer")]
        public ActionResult<CustomerUpdateResponse> Put([FromBody]CustomerUpdateRequest objCustomerReq)
        {
            if (ModelState.IsValid)
            {
                CustomerVerifyManager objcustomerManager = new CustomerVerifyManager();
                return Ok(objcustomerManager.UpdateCustomerVerifyDetails(objCustomerReq));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        //to get customer rejection/approval report
        [HttpGet("CustomerReport")]
        public ActionResult<CustomerReportResponse> Get(CustomerReportRequest objReq)
        {
            if (ModelState.IsValid)
            {
                CustomerVerifyManager objcustomerManager = new CustomerVerifyManager();
                return Ok(objcustomerManager.CustomerReportDetails(objReq));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}
