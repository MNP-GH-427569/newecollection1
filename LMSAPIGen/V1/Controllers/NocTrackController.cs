using LMSAPIGen.V1.Models.Request;
using LMSAPIGen.V1.Models.Response;
using LMSAPIGen.V1.Utilities;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using static LMSAPIGen.V1.Utilities.GeneralUtility;

namespace LMSAPIGen.V1.Controllers
{
    [TokenValidator]
    [Route("api/v1/NocTrack")]
    [ApiController]
    public class NocTrackController : Controller
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();
        [HttpGet("NewTrack")]
        public ActionResult<NocTrackResponse> Get([FromQuery]NocTrackRequest Request)
        {
            EncryptedResponse nwresponse = new EncryptedResponse();
            if (ModelState.IsValid)
            {
                string loanid = generalUtility.DecryptPassword(Request.Loan_ID);
                string Uri = appConfiguration.BaseUrlGen + "v1/NocTrack/NewTrack?Loan_ID=" + loanid + "";
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
                
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("PostNewNocTrack")]
        public ActionResult<PostNocResponse> Post([FromBody]PostNocRequest Request)
        {

            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/NocTrack/PostNewNocTrack";
                //PostNocResponse response = generalUtility.InvokePostHttpClient<PostNocResponse, PostNocRequest>(Request, Uri);
                EncryptedResponse response =generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("GetCustAddress")]
        public ActionResult<NocCustAddressResponse> GetCustAddress([FromQuery]NocCustAddressRequest Request)
        {
            EncryptedResponse nwresponse = new EncryptedResponse();
            if (ModelState.IsValid)
            {
                string custid = generalUtility.DecryptPassword(Request.Cust_ID);
                string addresstype = generalUtility.DecryptPassword(Request.Address_Type);
                string Uri = appConfiguration.BaseUrlGen + "v1/NocTrack/GetCustAddress?Cust_ID=" + custid + "&Address_Type=" + addresstype + "";
                //NocCustAddressResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<NocCustAddressResponse>(Uri, null);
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
