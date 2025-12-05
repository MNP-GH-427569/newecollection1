using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using APIBaseClassLibrary.V1.TokenAttribute;
using ECOLLECTIONPUBLIC.Utilities;
using ECOLLECTIONPUBLIC.V1.Models.Request;
using ECOLLECTIONPUBLIC.V1.Models.Response;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using static ECOLLECTIONPUBLIC.V1.Models.Request.CollectionUpdationRequest;

namespace ECOLLECTIONPUBLIC.V1.Controllers
{
    [TokenValidator]
    [Route("api/[controller]")]
    [ApiController]
    public class CollectionUpdationController : ControllerBase
    {
        GeneralUtility generalUtility = new GeneralUtility();
       AppConfiguration appConfiguration = new AppConfiguration();


        [HttpPost("CollectionUpdation")]
        public ActionResult<CollectionUpdationResponse> CollectionUpdation([FromBody]EncryptedRequest1 Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;

                string Uri = appConfiguration.BaseUrlGen + "v1/CollectionUpdation";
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
        public ActionResult<CollectionStatusResponse> CollectionStatus([FromBody]EncryptedRequest1 Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;

                string Uri = appConfiguration.BaseUrlGen + "v1/CollectionStatus";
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