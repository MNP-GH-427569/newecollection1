using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using APIBaseClassLibrary.V1.TokenAttribute;
using LMSAPIGen.V1.Models.Request;
using LMSAPIGen.V1.Models.Response;
using LMSAPIGen.V1.Utilities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LMSAPIGen.V1.Controllers
{
    [TokenValidator]
    [Route("api/v1/[controller]")]
    [ApiController]
    public class CollectionUpdationController : ControllerBase
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();


        [HttpPost("CollectionUpdation")]
        public ActionResult<CollectionUpdationResponse> CollectionUpdation([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;

                string Uri = appConfiguration.BaseUrlGen + "v1/CollectionUpdation/CollectionUpdation";
                //ChargeMasterResponse response = generalUtility.InvokePostHttpClient<ChargeMasterResponse, ChargeMasterRequest>(chargeMasterRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);

            }
            else
            {
                return BadRequest(ModelState);
            }

        }

        [HttpPost("CollectionStatus")]
        public ActionResult<CollectionStatusResponse> CollectionStatus([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;

                string Uri = appConfiguration.BaseUrlGen + "v1/CollectionUpdation/CollectionStatus";
                //ChargeMasterResponse response = generalUtility.InvokePostHttpClient<ChargeMasterResponse, ChargeMasterRequest>(chargeMasterRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);

            }
            else
            {
                return BadRequest(ModelState);
            }
        }

         [HttpPost("CollectionStatusUpdation")]
        public ActionResult<CollectionStatusUpdationResponse> CollectionUpdationStatus([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;

                string Uri = appConfiguration.BaseUrlGen + "v1/CollectionUpdation/CollectionStatusUpdation";
                //ChargeMasterResponse response = generalUtility.InvokePostHttpClient<ChargeMasterResponse, ChargeMasterRequest>(chargeMasterRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);

            }
            else
            {
                return BadRequest(ModelState);
            }



        }


        [HttpPost("FCL")]
        public ActionResult<FCLResponse> FCL([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;

                string Uri = appConfiguration.BaseUrlGen + "v1/CollectionUpdation/FCL";
                //ChargeMasterResponse response = generalUtility.InvokePostHttpClient<ChargeMasterResponse, ChargeMasterRequest>(chargeMasterRequest, Uri);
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