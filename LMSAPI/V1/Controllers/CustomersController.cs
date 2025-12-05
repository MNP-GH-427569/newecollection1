using LMSAPI.V1.BLL;
using LMSAPI.V1.Models.Response;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPI.V1.Controllers
{
    [Produces("application/json")]
    [Route("api/v1/Customers")]
    public class CustomersController : ControllerBase
    {
        CustomersManager customerManager = new CustomersManager();
        [HttpGet]
        public ActionResult<CustomerDataResponse> Get(int optionId, string searchValue, int productid)
        {
            if (ModelState.IsValid)
            {
                CustomerDataResponse customerDataResponse = customerManager.GetCustomer(optionId, searchValue, productid);
                return Ok(customerDataResponse);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}
