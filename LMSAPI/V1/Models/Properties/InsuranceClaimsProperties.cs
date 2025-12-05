using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPI.V1.Models.Properties
{
    public class ClaimsProperties
    {
        public string customer_name { get; set; }
        public string  CoApplicant { get; set; }
        
    }

    public class sendbackdocproperties
    {
        public string SEND_BACK_REMARKS { get; set; }
        public byte[] Credit_Shield_Application_form { get; set; }
        public byte[] Claim_Form { get; set; }
        public byte[] Death_Certificate { get; set; }
        public byte[] Nominee_Banking { get; set; }
        public byte[] Nominee_Kyc { get; set; }
        public byte[] Cause_of_Death_Certificate { get; set; }
        public byte[] Police_Records_FIR { get; set; }
        public byte[] Post_Morterm_Report { get; set; }
        public byte[] Others { get; set; }
    }

    public class sendbackhospproperties
    {
        public string SEND_BACK_REMARKS { get; set; }
        public byte[] hospi_claim_form { get; set; }
        public byte[] hospital_bills { get; set; }
        public byte[] nominee_banking { get; set; }
        public byte[] nominee_kyc { get; set; }
        public byte[] personal_accident_claim_form { get; set; }
        public byte[] ckyc_form { get; set; }
        public byte[] death_certificate { get; set; }
        public byte[] others { get; set; }

        public byte[] HOSPITAL_DISCHARGE_CARD { get; set; }
        public byte[] FIR_REPORT { get; set; }
        public byte[] POST_MORTERM_REPORT { get; set; }

    }

    

    public class InsuranceClaimsProperties
    {
        public string applicant_type { get; set; }
        public string Cause_of_Death { get; set; }
    }
    public class insuranceclaimcheckerProperties
    {
        public string CURRENT_CLAIM_STATUS { get; set; }
        public string REJECTED { get; set; }
        public string SETTLED { get; set; }
        public string LOAN_ACCOUNT_STATUS { get; set; }
    }
    public class insuranceclaimdocumentproperties
    {
        public string Insurance_claims { get; set; }
        public string applicant_type { get; set; }
        public string Customer_Name { get; set; }
        public string Date_of_Death { get; set; }
        public string Cause_of_Death { get; set; }
        public byte[] Credit_Shield_Application_form { get; set; }
        public byte[] Claim_Form { get; set; }
        public byte[] Death_Certificate { get; set; }
        public byte[] Nominee_Banking { get; set; }
        public byte[] Nominee_Kyc { get; set; }
        public byte[] Cause_of_Death_Certificate { get; set; }
        public byte[] Police_Records_FIR { get; set; }
        public byte[] Post_Morterm_Report { get; set; }
        public byte[] Others { get; set; }
    }
    public class insuranceclaimproperties
    {
        public string Insurance_claims { get; set; }
        public string applicant_type { get; set; }
        public string Customer_Name { get; set; }
        public string Date_of_Death { get; set; }
        public string Cause_of_Death { get; set; }
        public string causE_OF_DEATH_OTHER { get; set; }
        public byte[] Credit_Shield_Application_form { get; set; }
        public string CREDIT_SHIELD_APPLICATION_FORM_EXT { get; set; }
        public byte[] Claim_Form { get; set; }
        public string CLAIM_FORM_EXT { get; set; }
        public byte[] Death_Certificate { get; set; }
        public string DEATH_CERTIFICATE_EXT { get; set; }
        public byte[] Nominee_Banking { get; set; }
        public string NOMINEE_BANKING_EXT { get; set; }
        public byte[] Nominee_Kyc { get; set; }
        public string NOMINEE_KYC_EXT { get; set; }
        public byte[] Cause_of_Death_Certificate { get; set; }
        public string CAUSE_OF_DEATH_CERTIFICATE_EXT { get; set; }
        public byte[] Police_Records_FIR { get; set; }
        public string POLICE_RECORDS_FIR_EXT { get; set; }
        public byte[] Post_Morterm_Report { get; set; }
        public string POST_MORTERM_REPORT_EXT { get; set; }
        public byte[] Others { get; set; }
        public string OTHERS_EXT { get; set; }
        public string MAKER_REMARKS { get; set; }
        public string MAKER_BY { get; set; }
        public string MAKER_ON { get; set; }
        public string CHECKER_REMARKS { get; set; }
        public string CHECKER_BY { get; set; }
        public string CHECKER_ON { get; set; }
        public string CURRENT_CLAIM_STATUS { get; set; }
        public string REJECTED { get; set; }
        public string SETTLED { get; set; }
        public string SETTLEMENT_AMOUNT { get; set; }
        public string PAYMENT_UTRN { get; set; }
        public string SETTLEMENT_DATE { get; set; }
        public string LOAN_ACCOUNT_STATUS { get; set; }
        public string SEND_BACK_REMARKS { get; set; }

    }




}
