using LMSAPIGen.V1.Models.Request;
using LMSAPIGen.V1.Models.Response;
using LMSAPIGen.V1.Utilities;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPIGen.V1.Controllers
{
    [TokenValidator]
    [Produces("application/json")]
    [Route("api/v1/WelcomeLetter")]
    public class WelcomeLetterController : Controller
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();
        [HttpPost]
        public ActionResult<WelcomeLetterResponse> Get([FromBody] WelcomeLetterRequest request)
        {
            WelcomeLetterResponse response = new WelcomeLetterResponse();
            if (ModelState.IsValid)
            {

                string firmid = generalUtility.DecryptPassword(request.FIRM_ID);
                string LOAN_NO1 = generalUtility.DecryptPassword(request. LOAN_NO);


                



                InstallmentScheduleResponse installmentScheduleResponse = new InstallmentScheduleResponse();
                InstallmentScheduleRequest installmentScheduleRequest = new InstallmentScheduleRequest();
                string Uri1 = appConfiguration.BaseUrlGen + "v1/Reports/getInstallmentSchedule?FIRM_ID=" + Convert.ToInt32(firmid) + "&LOAN_NO=" + LOAN_NO1 + "";
                installmentScheduleResponse = generalUtility.InvokeGetHttpClientWithoutRequest<InstallmentScheduleResponse>(Uri1, null);
                response.status = installmentScheduleResponse.status;
                response.installmentSchList = installmentScheduleResponse.installmentSchList;


                CustomerDetailsResponse customerDetailsResponse = new CustomerDetailsResponse();
                CustomerDetailsRequest customerDetailsRequest = new CustomerDetailsRequest();
                string Uri2 = appConfiguration.BaseUrlGen + "v1/Reports/getCustomerDetails?FIRM_ID=" + Convert.ToInt32(firmid) + "&LOAN_NO=" + LOAN_NO1 + "";
                customerDetailsResponse = generalUtility.InvokeGetHttpClientWithoutRequest<CustomerDetailsResponse>(Uri2, null);
                response.customerDtlsList = customerDetailsResponse.customerDtlsList;

                WLGeneralParameterResponse wLGeneralParameterResponse = new WLGeneralParameterResponse();
                string Uri3 = appConfiguration.BaseUrlGen + "v1/WLGeneralParameter";
                wLGeneralParameterResponse = generalUtility.InvokeGetHttpClientWithoutRequest<WLGeneralParameterResponse>(Uri3, null);
                response.duplicateNoc = wLGeneralParameterResponse.duplicateNoc;
                response.preclosureAfter = wLGeneralParameterResponse.preclosureAfter;
                response.preclosureWithin = wLGeneralParameterResponse.preclosureWithin;
                response.postDatedCheques = wLGeneralParameterResponse.postDatedCheques;
                response.chequeDishonor = wLGeneralParameterResponse.chequeDishonor;
                response.fieldvisitCharge = wLGeneralParameterResponse.fieldvisitCharge;
                response.actualpaymentDue = wLGeneralParameterResponse.actualpaymentDue;


                InstallmentDtlResponse installmentDtlResponse = new InstallmentDtlResponse();
                string Uri4 = appConfiguration.BaseUrlGen + "v1/Collection1/getInstDetails?LOGIN_ID=" + LOAN_NO1 + "";
                installmentDtlResponse = generalUtility.InvokeGetHttpClientWithoutRequest<InstallmentDtlResponse>(Uri4, null);
                response.instDetailsList = installmentDtlResponse.instDetailsList;



                WLDataResponse wLDataResponse = new WLDataResponse();
                WLDataRequest wLDataRequest = new WLDataRequest();
                wLDataRequest.loanId = LOAN_NO1;
                string Uri5 = appConfiguration.BaseUrlGen + "v1/WLGeneralParameter";
                wLDataResponse = generalUtility.InvokePostHttpClient<WLDataResponse, WLDataRequest>(wLDataRequest, Uri5);
                response.propeties = wLDataResponse.propeties;
                //EncryptedResponse response1 = response.
                string contents = JsonConvert.SerializeObject(response);
                string str = generalUtility.EncryptPassword(contents);

                EncryptedResponse response1 = new EncryptedResponse();
                response1.message = str;
                return Ok(response1);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
} 
