using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPIGen.V1.Models.Properties
{
    public class hospitalinsuranceproperties
    {

        public class hospitalclaimdocumentproperties
        {
            public string Insurance_claims { get; set; }
            public string applicant_type { get; set; }
            public string Customer_Name { get; set; }
            public string Date_of_Death { get; set; }
            public string Cause_of_Death { get; set; }
            public string causE_OF_DEATH_OTHER { get; set; }
            public byte[] HOSPI_CLAIM_FORM { get; set; }
            public string HOSPI_CLAIM_FORM_EXT { get; set; }
            public byte[] Hospital_Discharge_Card { get; set; }
            public string HOSPITAL_DISCHARGE_CARD_EXT { get; set; }
            public byte[] HOSPITAL_BILLS { get; set; }
            public string HOSPITAL_BILLS_EXT { get; set; }
            public byte[] Nominee_Banking { get; set; }
            public string NOMINEE_BANKING_EXT { get; set; }
            public byte[] Nominee_Kyc { get; set; }
            public string NOMINEE_KYC_EXT { get; set; }
            public byte[] PERSONAL_ACCIDENT_CLAIM_FORM { get; set; }
            public string PERSONAL_ACCIDENT_CLAIM_FORM_EXT { get; set; }
            public byte[] CKYC_FORM { get; set; }
            public string CKYC_FORM_EXT { get; set; }
            public byte[] DEATH_CERTIFICATE { get; set; }
            public string DEATH_CERTIFICATE_EXT { get; set; }
            public byte[] fir_report { get; set; }
            public string FIR_REPORT_EXT { get; set; }
            public byte[] POST_MORTERM_REPORT { get; set; }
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
        public class HospitalinsuranceclaimViewerProperties
        {
            public string Insurance_claims { get; set; }
            public string applicant_type { get; set; }
            public string Customer_Name { get; set; }
            public string Date_of_Death { get; set; }
            public string Cause_of_Death { get; set; }
            public byte[] HOSPI_CLAIM_FORM { get; set; }
            public byte[] Hospital_Discharge_Card { get; set; }
            public byte[] HOSPITAL_BILLS { get; set; }
            public byte[] Nominee_Banking { get; set; }
            public byte[] Nominee_Kyc { get; set; }
            public byte[] PERSONAL_ACCIDENT_CLAIM_FORM { get; set; }
            public byte[] CKYC_FORM { get; set; }
            public byte[] DEATH_CERTIFICATE { get; set; }
            public byte[] fir_report { get; set; }
            public byte[] POST_MORTERM_REPORT { get; set; }
            public byte[] Others { get; set; }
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

        }
    }
}
