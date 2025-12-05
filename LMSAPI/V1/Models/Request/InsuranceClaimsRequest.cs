using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPI.V1.Models.Request
{
    public class InsuranceClaimsRequest
    {
        public int flag { get; set; }
        public string loan_id { get; set; }
    }
    public class InsuranceinsertRequest
    {
        public int flag { get; set; }
        public string Loan_id { get; set; }
        public string Insurance_claims { get; set; }
        public string applicant_type { get; set; }
        public string Customer_Name { get; set; }
        public string Date_of_Death { get; set; }
        public string Cause_of_Death { get; set; }
        public string MAKER_REMARKS { get; set; }
        public string MAKER_BY { get; set; }
        public string CAUSE_OF_DEATH_OTHER { get; set; }
    }
    public class InsuranceDocumentUploadRequest
    {
        public string Credit_Shield_Application_form { get; set; }
        public string CREDIT_SHIELD_APPLICATION_FORM_EXT { get; set; }
        public string Claim_Form { get; set; }
        public string CLAIM_FORM_EXT { get; set; }
        public string Death_Certificate { get; set; }
        public string DEATH_CERTIFICATE_EXT { get; set; }
        public string Nominee_Banking { get; set; }
        public string NOMINEE_BANKING_EXT { get; set; }
        public string Nominee_Kyc { get; set; }
        public string NOMINEE_KYC_EXT { get; set; }
        public string Cause_of_Death_Certificate { get; set; }
        public string CAUSE_OF_DEATH_CERTIFICATE_EXT { get; set; }
        public string Police_Records_FIR { get; set; }
        public string POLICE_RECORDS_FIR_EXT { get; set; }
        public string Post_Morterm_Report { get; set; }
        public string POST_MORTERM_REPORT_EXT { get; set; }
        public string Others { get; set; }
        public string OTHERS_EXT { get; set; }
        public string Loan_id { get; set; }
        
        
      
    }
    public class hospitalInsuranceDocumentUploadRequest
    {
        public string HOSPI_CLAIM_FORM { get; set; }
        public string HOSPI_CLAIM_FORM_EXT { get; set; }
        public string Hospital_Discharge_Card { get; set; }
        public string HOSPITAL_DISCHARGE_CARD_EXT { get; set; }
        public string HOSPITAL_BILLS { get; set; }
        public string HOSPITAL_BILLS_EXT { get; set; }
        public string NOMINEE_BANKING { get; set; }
        public string NOMINEE_BANKING_EXT { get; set; }
        public string NOMINEE_KYC { get; set; }
        public string NOMINEE_KYC_EXT { get; set; }
        public string PERSONAL_ACCIDENT_CLAIM_FORM { get; set; }
        public string PERSONAL_ACCIDENT_CLAIM_FORM_EXT { get; set; }
        public string CKYC_FORM { get; set; }
        public string CKYC_FORM_EXT { get; set; }
        public string DEATH_CERTIFICATE { get; set; }
        public string DEATH_CERTIFICATE_EXT { get; set; }
        public string POST_MORTERM_REPORT { get; set; }
        public string POST_MORTERM_REPORT_EXT { get; set; }
        public string FIR_REPORT { get; set; }
        public string FIR_REPORT_EXT { get; set; }
        public string Others { get; set; }
        public string OTHERS_EXT { get; set; }
        
        public string Loan_id { get; set; }

       
    }
    public class ClaimCheckerFetchdataRequest
    {
        public string Loan_id { get; set; }
        public int flag { get; set; }
    }
    public class ClaimCheckerinsertRequest
    {
        public int flag { get; set; }
        public string loan_id { get; set; }
        public string current_claim_status { get; set; }
        public string rejected { get; set; }
        public string settled { get; set; }
        public string Settlement_Amount { get; set; }
        public string Payment_UTRN { get; set; }
        public string Settlement_Date { get; set; }
        public string Loan_Account_Status { get; set; }
        public string CHECKER_REMARKS { get; set; }
        public string CHECKER_BY { get; set; }
        public string SEND_BACK_REMARKS { get; set; }
        

    }
    public class hospitalclaimviewerRequest
    {
        public string Loan_id { get; set; }
        public int flag { get; set; }
    }
}
