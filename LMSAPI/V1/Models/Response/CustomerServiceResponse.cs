using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using APIBaseClassLibrary.V1.Models.Response;
using LMSAPI.V1.Models.Properties;


namespace LMSAPI.V1.Models.Response
{
    public class CustomerServiceResponse: BaseResponse
    {
        public List<ServiceCustLoanProperties> loanDataList { get; set; }
        public string outputMessage { get; set; }


    }

    public class SOALoanDetailsResponse : BaseResponse
    {
        public List<SOALoanDetailsProperties> dataList { get; set; }

        public List<SOALoanDataProperties> dataList2 { get; set; }
        public string message { get; set; }
        public string loan_matured_or_not { get; set; }

        public string Installment_Paid_No_Amount { get; set; }
        public string Installment_Pending_No_Amount { get; set; }
        public string Future_Installment_No_Amount { get; set; }
        public string Agreement_Id { get; set; }
        public string Product { get; set; }
        public string Scheme { get; set; }
        public string Anchor_Catagory { get; set; }
        public string Installment_plan { get; set; }
        public string Currency { get; set; }
        public string Instl_Start_Date { get; set; }
        public string Instl_End_Date { get; set; }
        public string Tenure { get; set; }
        public string Collateral_linked_Loan { get; set; }
        public string LPI_Rate_Amount { get; set; }
        public string Is_Settlement { get; set; }
        public string Loan_Status { get; set; }
        public string Branch { get; set; }
        public string Anchor_Code { get; set; }
        public string No_of_Adv_Inst_Amount { get; set; }
        public string Priority_Sector_Lending { get; set; }
        public string Asset_Classification { get; set; }
        public string Repayment_Frequency { get; set; }
        public string Disbursal_Status { get; set; }
        public string Disbursal_Payment_Status { get; set; }
        public string Is_Legally { get; set; }
        public string Current_Overdue { get; set; }
        public string Current_Late_Payment_Interest { get; set; }
        public string Current_LPF_Receivable { get; set; }
        public string Interest_Accrued_At_Termination { get; set; }
        public string Balance_Principal { get; set; }
        public string Total_Outstanding { get; set; }

        /////////////////////////////////////////////////////

        public string Loan_Booking_Disbursal { get; set; }
        public string Loan_debit { get; set; }
        public string Loan_credit { get; set; }
        public string Loan_closing { get; set; }

        public string Installments { get; set; }
        public string Instmnt_debit { get; set; }
        public string Instmnt_credit { get; set; }
        public string Instmnt_closing { get; set; }

        public string Instrument_return_charges { get; set; }
        public string Instrument_debit { get; set; }
        public string Instrument_credit { get; set; }
        public string Instrument_closing { get; set; }

        public string Late_Payment_Interest { get; set; }
        public string Late_Payment_debit { get; set; }
        public string Late_Payment_credit { get; set; }
        public string Late_Payment_closing { get; set; }


        public string Future_Knock_Off { get; set; }
        public string Future_Knock_debit { get; set; }
        public string Future_Knock_credit { get; set; }
        public string Future_Knock_closing { get; set; }


        public string Outstanding { get; set; }
        public string Outstanding_debit { get; set; }
        public string Outstanding_credit { get; set; }
        public string Outstanding_closing { get; set; }



    }





    public class CustomerAddressDetailsResponse : BaseResponse
    {
        public List<CustomerAddressDetailsProperties> DataList { get; set; }
        public string outputMessage { get; set; }


    }


    public class GetCustomerDetailsResponse : BaseResponse
    {
        public List<GetCustomerDetailsProperties> DataList { get; set; }
        public string outputMessage { get; set; }
       


    }

    public class GetCustomerAddressUpdateResponse : BaseResponse
    {
        public List<GetCustomerAddressUpdateProperties> dataList { get; set; }
        public string message { get; set; }
    }


    public class GetCommunicationBlk_UnblkResponse : BaseResponse
    {
        public List<GetCommunicationBlk_UnblkProperties> dataList { get; set; }
        public string message { get; set; }
    }



    public class CustomerAddressUpdateResponse : BaseResponse
         {
          
           public string outputMessage { get; set; }


         }
    public class customerModifyResponse : BaseResponse
    {
        public List<CustomerModifyProperties> CustmList { get; set; }
        public string Message { get; set; }
    }
    public class CustomerUpdateingResponce : BaseResponse
    {
        public string message { get; set; }
    }
    public class FirstCutSumparkResponse : BaseResponse
    {
        public string message { get; set; }
    }

}
