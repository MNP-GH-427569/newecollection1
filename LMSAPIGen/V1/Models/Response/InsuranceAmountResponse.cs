using APIBaseClassLibrary.V1.Models.Response;
using LMSAPIGen.V1.Models.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPIGen.V1.Models.Response
{
    public class InsuranceAmountResponse : BaseResponse
    {
        public List<InsuranceAmountProperties> InsuranceAmountList { get; set; }
        public List<InsuranceAmountProperties1> InsuranceAmount1List { get; set; }
    }

    public class InsurancePayableResponse : BaseResponse
    {
        public List<InsuranceAmountProperties2> InsuranceAmount2List { get; set; }

    }

    public class InsuranceDropDownResponse : BaseResponse
    {
        public List<InsuranceAmountProperties3> InsuranceAmount3List { get; set; }

    }


    public class GetInsurancePayableResponse : BaseResponse
    {
        public List<GetInsurancePayableProperties> GetInsurancePayableList { get; set; }

    }

    public class GDDVResponse : BaseResponse
    {
        public List<DDVProperties> DDVList { get; set; }

    }

    public class PaymentReversalResponse : BaseResponse
    {
       // public List<PaymentReversalProperties> PaymentReversalList { get; set; }

    }

    public class PaymentCancelResponse : BaseResponse
    {
        public List<PaymentCancelProperties> CancelList { get; set; }

    }

    public class GetPaymentCancelResponse : BaseResponse
    {
        public List<GetPaymentCancelProperties> GetList { get; set; }

        public List<GetPaymentCancel1Properties> Get1List { get; set; }

    }

    public class PaymentCancelSearchResponse : BaseResponse
    {
      //  public List<PaymentCancelSearchProperties> SearchList { get; set; }
        public List<PaymentStatusProperties> StatusList { get; set; }

    }
    public class DatewisereportResponse : BaseResponse
    {
        public List<DatewisereportProperties> DatewisereportList { get; set; }




    }

    public class ProductsResponse : BaseResponse
    {
        public List<ProductsProperties> ProductsList { get; set; }

    }

    public class BankdetailsResponse : BaseResponse
    {
        public List<BankdetailsProperties> BankdetailsList { get; set; }

    }
    public class UtrNumberResponse : BaseResponse
    {
        public List<BankdetailsProperties> utrList { get; set; }

    }

}
