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
    [Route("api/v1/Dealer")]
    public class DealerController : Controller
    {

        [HttpGet("getDealerData")]
        public ActionResult<DealerResponse> Get([FromQuery]GeneralRequest generalRequest)
        {
            if (ModelState.IsValid)
            {
                DealerManager dealerManager = new DealerManager();
                return Ok(dealerManager.GetDealerData(generalRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getDealerDtls")]
        public ActionResult<DealerResponse> Get([FromQuery]GeneralRequest generalRequest, int dealerType)
        {
            if (ModelState.IsValid)
            {
                DealerManager dealerManager = new DealerManager();
                return Ok(dealerManager.GetDealerDtls(generalRequest, dealerType));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getDealerBranchData")]
        public ActionResult<DealerBranchResponse> Get([FromQuery]FirmRequest firmRequest, int dealerID)
        {
            if (ModelState.IsValid)
            {
                DealerManager dealerManager = new DealerManager();
                return Ok(dealerManager.GetDealerBranchDtls(firmRequest, dealerID));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getAllAccountDetails")]
        public ActionResult<AccountSearchResponse> Get([FromQuery]FirmRequest firmRequest)
        {
            if (ModelState.IsValid)
            {
                DealerManager dealerManager = new DealerManager();
                return Ok(dealerManager.GetAllAccountList(firmRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("VerifyGSTIN")]
        public ActionResult<GSTINCheckResponse> Get(string dealerID, string GSTIN, int addressId)
        {
            if (ModelState.IsValid)
            {
                DealerManager dealerManager = new DealerManager();
                GSTINCheckResponse gstinCheckResponse = dealerManager.VerifyGSTIN(dealerID, GSTIN, addressId);
                return Ok(gstinCheckResponse);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost]
        public ActionResult<DealerResponse> Post([FromBody]DealerRequest dealerRequest)
        {
            if (ModelState.IsValid)
            {
                DealerManager dealerManager = new DealerManager();
                return Ok(dealerManager.AddDealerData(dealerRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("UpdateDealer")]
        public ActionResult<DealerResponse> Put([FromBody]DealerRequest dealerRequest)
        {
            if (ModelState.IsValid)
            {
                DealerManager dealerManager = new DealerManager();
                return Ok(dealerManager.UpdateDealerData(dealerRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("DeleteDealer")]
        public ActionResult<DealerResponse> Patch([FromBody]DealerRequest dealerRequest)
        {
            if (ModelState.IsValid)
            {
                DealerManager dealerManager = new DealerManager();
                return Ok(dealerManager.DeleteDealerData(dealerRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPost("UpdateDealerStatus")]
        public ActionResult<UpdateDealerResponse> Put([FromBody]UpdateDealerRequest dealerRequest)
        {
            if (ModelState.IsValid)
            {
                DealerManager dealerManager = new DealerManager();
                return Ok(dealerManager.UpdateDealerStatus(dealerRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpGet("getInActiveDealer")]
        public ActionResult<InactiveDealerResponse> Get([FromQuery]GeneralRequest generalRequest, [FromQuery] InactiveDealerRequest objReq)
        {
            if (ModelState.IsValid)
            {
                DealerManager dealerManager = new DealerManager();
                return Ok(dealerManager.GetInActiveDealer(generalRequest, objReq));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getDealerImage")]
        public ActionResult<DealerImageResponse> Get(int DealerId)
        {
            if (ModelState.IsValid)
            {
                DealerManager dealerManager = new DealerManager();
                return Ok(dealerManager.GetDealerImageDtl(DealerId));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getDealerDataas")]
        public ActionResult<DealerResponse> GetData([FromQuery]GeneralRequest generalRequest, int dealer_id)
        {
            if (ModelState.IsValid)
            {
                DealerManager dealerManager = new DealerManager();
                return Ok(dealerManager.GetDealerDataas(generalRequest, dealer_id));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }



        //[HttpPost("GetApprovalDealerList")]
        //public ActionResult<ApprovalDealerResponse> Post([FromBody]GeneralRequest generalRequest)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        DealerManager dealerManager = new DealerManager();
        //        return Ok(dealerManager.GetApprovalDealerList(generalRequest));
        //    }
        //    else
        //    {
        //        return BadRequest(ModelState);
        //    }
        //}

        //[HttpGet("GetAttachment")]
        //public ActionResult<DealerDocResponse> Post([FromQuery]int DealerID)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        DealerManager dealerManager = new DealerManager();
        //        return Ok(dealerManager.GetDealerAttachement(DealerID));
        //    }
        //    else
        //    {
        //        return BadRequest(ModelState);
        //    }
        //}

        //[HttpGet("Document/{documentNo}")]
        //public ActionResult<DocumentDealerResponse> GetDocument(int documentNo)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        DealerManager dealerManager = new DealerManager();
        //        DocumentDealerResponse DocumentsResponse = dealerManager.getDoc(documentNo);
        //        return Ok(DocumentsResponse);
        //    }
        //    else
        //    {
        //        return BadRequest(ModelState);
        //    }
        //}

        //[HttpPost("DealerApproval")]
        //public ActionResult<UpdateDealerResponse> Post([FromBody]UpdateDealerRequest dealerRequest)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        DealerManager dealerManager = new DealerManager();
        //        return Ok(dealerManager.DealerApproval(dealerRequest));
        //    }
        //    else
        //    {
        //        return BadRequest(ModelState);
        //    }
        //}


    }
}


