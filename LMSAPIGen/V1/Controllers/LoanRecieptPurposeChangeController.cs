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
    [Route("api/v1/[controller]")]
    [ApiController]
    public class LoanRecieptPurposeChangeController : ControllerBase
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();
        [HttpPost("LoanRecieptPurposeChange")]
        public ActionResult<LoanRecieptPurposeChangeResponse> LoanRecieptPurposeChange([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/LoanRecieptPurposeChange/LoanRecieptPurposeChange";
                //InstrumentRealisationResponse response = generalUtility.InvokePostHttpClient<InstrumentRealisationResponse, InstrumentRealisationRequest>(instrumentRealisationRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);

            }
            else
            {
                return BadRequest(ModelState);
            }
        }



        [HttpPost("PurposeUpdate")]
        public ActionResult<PurposeUpdateResponse> PurposeUpdate([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/LoanRecieptPurposeChange/PurposeUpdate";
                //InstrumentRealisationResponse response = generalUtility.InvokePostHttpClient<InstrumentRealisationResponse, InstrumentRealisationRequest>(instrumentRealisationRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);

            }
            else
            {
                return BadRequest(ModelState);
            }
        }


        [HttpPost("LoanRecieptInsert")]
        public ActionResult<LoanRecieptInsertResponse> LoanRecieptInsert([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/LoanRecieptPurposeChange/LoanRecieptInsert";
                //InstrumentRealisationResponse response = generalUtility.InvokePostHttpClient<InstrumentRealisationResponse, InstrumentRealisationRequest>(instrumentRealisationRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);

            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPost("GetLoanReciept")]
        public ActionResult<GetLoanRecieptResponse> GetLoanReciept([FromBody]EncryptedRequest request)

        {
            if (ModelState.IsValid)
            {

                string str = request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/LoanRecieptPurposeChange/GetLoanReciept";
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);

            }
            else
            {
                return BadRequest(ModelState);
            }
        }


        [HttpPost("LoanRecieptDashboard")]

        public ActionResult<LoanRecieptDashboardResponse> LoanRecieptDashboard([FromBody]EncryptedRequest request)
        {
            if (ModelState.IsValid)
            {
                string str = request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/LoanRecieptPurposeChange/LoanRecieptDashboard";
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);

                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPost("LoanRecieptDropdown")]

        public ActionResult<LoanRecieptDropdownResponse> LoanRecieptDropdown([FromBody]EncryptedRequest request)
        {
            if (ModelState.IsValid)
            {
                string str = request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/LoanRecieptPurposeChange/LoanRecieptDropdown";
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);

                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }


        [HttpPost("Confirm")]

        public ActionResult<ConfirmResponse> Confirm([FromBody]EncryptedRequest request)
        {
            if (ModelState.IsValid)
            {
                string str = request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/LoanRecieptPurposeChange/Confirm";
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
