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
    [Produces("application/json")]
    [Route("api/v1/Customers")]
    public class CustomersController : Controller
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();
        EncryptedResponse nwresponse = new EncryptedResponse();
        [HttpGet]
        public ActionResult<CustomerDataResponse> Get(string optionId, string searchValue, string productid)
        {


            if (ModelState.IsValid)
            {
                string searchvalue = generalUtility.DecryptPassword(searchValue);
                string optionid = generalUtility.DecryptPassword(optionId);
                string product = generalUtility.DecryptPassword(productid);
                int optionid1 = Convert.ToInt32(optionid);
                int product1 = Convert.ToInt32(product);
                //  CustomerDataResponse customerDataResponse = customerManager.GetCustomer(optionId, searchValue);
                string Uri = appConfiguration.BaseUrlGen + "v1/Customers?optionId=" + optionid1 + "&searchValue=" + searchvalue + "&productid=" + product1 + " ";
                //CustomerDataResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<CustomerDataResponse>(Uri, null);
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
