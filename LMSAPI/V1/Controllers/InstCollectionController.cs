using System;
using System.Collections.Generic;
using System.Linq;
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
    [Route("api/v1/InstallmentCollection")]
    public class InstCollectionController : Controller
    {
        [HttpGet("getEmployeeName")]
        public ActionResult<EmployeeResponse> Get([FromQuery]EmployeeRequest employeeRequest)
        {
            if (ModelState.IsValid)
            {
                InstCollectionManager instCollectionManager = new InstCollectionManager();
                return Ok(instCollectionManager.GetEmployeeName(employeeRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
       
            [HttpGet("getEmployeeName1")]
            public ActionResult<EmployeeResponse> getEmployeeName1([FromQuery]EmployeeRequest employeeRequest)
            {
                if (ModelState.IsValid)
                {
                    InstCollectionManager instCollectionManager = new InstCollectionManager();
                    return Ok(instCollectionManager.GetEmployeeName1(employeeRequest));
                }
                else
                {
                    return BadRequest(ModelState);
                }
            }
            [HttpGet("getSearchData")]
        public ActionResult<CommonMasterReponse> Get(int firmID)
        {
            if (ModelState.IsValid)
            {
                InstCollectionManager instCollectionManager = new InstCollectionManager();
                return Ok(instCollectionManager.GetSearchData(firmID));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("GetDataFromSearch")]
        public ActionResult<CommonMasterReponse> GetDataFromSearch(int firmID)
        {
            if (ModelState.IsValid)
            {
                InstCollectionManager instCollectionManager = new InstCollectionManager();
                return Ok(instCollectionManager.GetDataFromSearch(firmID));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getLoanData")]
        public ActionResult<InstCollectionResponse> Get([FromQuery]LoanSearchRequest loanSearchRequest, GeneralRequest generalRequest)
        {
            if (ModelState.IsValid)
            {
                InstCollectionManager instCollectionManager = new InstCollectionManager();
                return Ok(instCollectionManager.GetLoanData(loanSearchRequest, generalRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getDataOfLoan")]
        public ActionResult<InstCollectionResponse> getDataOfLoan([FromQuery]LoanSearchRequest loanSearchRequest, GeneralRequest generalRequest)
        {
            if (ModelState.IsValid)
            {
                InstCollectionManager instCollectionManager = new InstCollectionManager();
                return Ok(instCollectionManager.GetDataOfLoan(loanSearchRequest, generalRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getLoanDetails")]
        public ActionResult<InstCollectionResponse> Get([FromQuery]LoanDataRequest loanDataRequest)
        {
            if (ModelState.IsValid)
            {
                InstCollectionManager instCollectionManager = new InstCollectionManager();
                return Ok(instCollectionManager.GetLoanDetails(loanDataRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getLoanDetails1")]
        public ActionResult<InstCollectionResponse> getLoanDetails1([FromQuery]LoanDataRequest loanDataRequest)
        {
            if (ModelState.IsValid)
            {
                InstCollectionManager instCollectionManager = new InstCollectionManager();
                return Ok(instCollectionManager.GetLoanDetails1(loanDataRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getAccountDetails")]
        public ActionResult<AccountSearchResponse> Get([FromQuery]AccountSearchRequest accountSearchRequest)
        {
            if (ModelState.IsValid)
            {
                InstCollectionManager instCollectionManager = new InstCollectionManager();
                return Ok(instCollectionManager.GetAccountList(accountSearchRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getAccountDetails1")]
        public ActionResult<AccountSearchResponse> getAccountDetails1([FromQuery]AccountSearchRequest accountSearchRequest)
        {
            if (ModelState.IsValid)
            {
                InstCollectionManager instCollectionManager = new InstCollectionManager();
                return Ok(instCollectionManager.GetAccountList1(accountSearchRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getSubAccountDetails")]
        public ActionResult<SubAccountSearchResponse> Get([FromQuery]SubAccountSearchRequest subAccountSearchRequest)
        {
            if (ModelState.IsValid)
            {
                InstCollectionManager instCollectionManager = new InstCollectionManager();
                return Ok(instCollectionManager.GetSubAccountList(subAccountSearchRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost]
        public ActionResult<InstCollectionResponse> Post([FromBody]InstCollectionRequest instCollectionRequest)
        {
            if (ModelState.IsValid)
            {
                InstCollectionManager instCollectionManager = new InstCollectionManager();

                return Ok(instCollectionManager.AddInstCollection(instCollectionRequest));

            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getAccounts")]
        public ActionResult<AccountSearchResponse> Get()
        {
            if (ModelState.IsValid)
            {
                LoansManager loansManager = new LoansManager();
                return Ok(loansManager.GetAccounts());
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getAccounts1")]
        public ActionResult<AccountSearchResponse> getAccounts1()
        {
            if (ModelState.IsValid)
            {
                LoansManager loansManager = new LoansManager();
                return Ok(loansManager.GetAccounts1());
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getLoanDataDetails")]
        public ActionResult<LoanSearchResponse> Get([FromQuery]LoanSearchRequest loanSearchRequest)
        {
            if (ModelState.IsValid)
            {
                InstCollectionManager instCollectionManager = new InstCollectionManager();
                return Ok(instCollectionManager.GetLoanDataDetails(loanSearchRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("GetDetailsOfLoanData")]
        public ActionResult<LoanSearchResponse> GetDetailsOfLoanData([FromQuery]LoanSearchRequest loanSearchRequest)
        {
            if (ModelState.IsValid)
            {
                InstCollectionManager instCollectionManager = new InstCollectionManager();
                return Ok(instCollectionManager.GetDetailsOfLoanData(loanSearchRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}
