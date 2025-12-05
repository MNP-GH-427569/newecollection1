using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPI.V1.Models.Properties
{
    public class InsuranceAmountProperties
    {
        public string loan_id { get; set; }
        public string application_id { get; set; }

        public string state_name { get; set; }

        public string loan_date { get; set; }

        public string customer_name { get; set; }

        public string address { get; set; }

        public string age { get; set; }

        public string dob { get; set; }

        public string gender { get; set; }
        public string dealer_name { get; set; }
        public string nominee_name { get; set; }
        public string nominee_dob { get; set; }
        public string nominee_gender { get; set; }
        public string relation_name { get; set; }
        public string sum_assured_tenure { get; set; }

        public string sum_assured_amt { get; set; }

        public string premium_amt { get; set; }
       
     
    }

    public class InsuranceAmountProperties1
    {
        public string bank_name { get; set; }
       // public string beneficiary_name { get; set; }
    public string BNK_ACCOUNT_NO { get; set; }
    public string ifsc_code { get; set; }
    }
    public class InsuranceAmountProperties5
    {
        public string loan_id { get; set; }

    }

    public class InsuranceAmountProperties6
    {
        public string loan_id { get; set; }

    }


    public class InsuranceAmountProperties2
    {
        public string loan_id { get; set; }
        public string application_id { get; set; }

        public string loan_date { get; set; }
        public string state_name { get; set; }

        public string customer_name { get; set; }

        public string address { get; set; }

        public string age { get; set; }

        public string dob { get; set; }

        public string gender { get; set; }
        public string dealer_name { get; set; }
        public string nominee_name { get; set; }
        public string nominee_dob { get; set; }
        public string nominee_gender { get; set; }
        public string relation_name { get; set; }
        public string sum_assured_tenure { get; set; }

        public string sum_assured_amt { get; set; }

        public string premium_amt { get; set; }



    }

    public class InsuranceAmountProperties3
    {
        public string dealer_id { get; set; }
        public string dealer_name { get; set; }
    }

    public class PaymentReversalProperties
    {
        public string LoanId { get; set; }
        public int Firm_ID { get; set; }
        public int Branch_ID { get; set; }
        public string request_id { get; set; }
        public string desicionId { get; set; }
        public string Approvedby { get; set; }
        public string Approvername { get; set; }
        public string Approvedremarks { get; set; }

        public string Enter_By { get; set; }
    }
    public class PaymentReversal1Properties
    {
        public string loan_Id { get; set; }
        public int Payment_cancel_id { get; set; }
        public string Enter_By { get; set; }
        public string cancel_id { get; set; }
        public string approval_remark { get; set; }
        public string approver_name { get; set; }
        public string approved_by { get; set; }
        public int flag { get; set; }
        public string appstatus { get; set; }
    }
        public class GetInsurancePayableProperties
    { 
            public string loan_id { get; set; }
            public string application_id { get; set; }
            public string loan_date { get; set; }
            public string state_name { get; set; }
    
            public string customer_name { get; set; }
            public string address { get; set; }
            public string age { get; set; }
            public string dob { get; set; }
            public string gender { get; set; }
            public string dealer_name { get; set; }
            public string nominee_name { get; set; }
            public string nominee_dob { get; set; }
            public string nominee_gender { get; set; }
            public string relation_name { get; set; }
            public string sum_assured_tenure { get; set; }
            public string sum_assured_amt { get; set; }
            public string premium_amt { get; set; }
            public string bank_name { get; set; }
            public string bnk_account_no { get; set; }
            public string ifsc_code { get; set; }
            public string paymode { get; set; }
            public string sub_acc { get; set; }
            public string remarks { get; set; }
            public string enter_by { get; set; }
            public string enter_date { get; set; }
            public string send_back { get; set; }
            public string approved_by { get; set; }
            public string approved_date { get; set; }
            public string approval_remark { get; set; }
            public string request_id { get; set; }
            public string enter_name { get; set; }
            public string approver_name { get; set; }
            public string product_id { get; set; }
        public string loan_from_date { get; set; }
        public string loan_to_date { get; set; }


    }

    public class DDVProperties
    {

            public int application_id { get; set; }
            public string approving_credit_officer_id { get; set; }
            public string approving_credit_officer_name { get; set; }
            public string accomodation_type { get; set; }
            public string loan_account_no { get; set; }
            public string stop_bill_flag { get; set; }
            public string approval_date { get; set; }
            public string disbursal_date { get; set; }
            public string applicant_coapplicant { get; set; }
            public string customer_number { get; set; }
            public decimal disbursed_amount { get; set; }
            public string scheme_code { get; set; }
            public string scheme { get; set; }
            public string loan_branch { get; set; }
            public string sourcing_branch { get; set; }
            public string salutation { get; set; }
            public string customer_type { get; set; }
            public string non_indv_cust_name { get; set; }
            public string customer_name { get; set; }
            public int age { get; set; }
            public string dob { get; set; }
            public string gender { get; set; }
            public string marital_status { get; set; }
            public string segment { get; set; }
            public decimal asset_cost { get; set; }
            public decimal sanctioned_amount { get; set; }
            public decimal loan_amount { get; set; }
            public decimal total_charges { get; set; }
            public decimal kotak_credit_shield_premium { get; set; }
            public decimal hdfc_credit_shield_premium { get; set; }
            public decimal bajaj_allianz_credit_shield { get; set; }
            public decimal hdfc_credit_shield_float { get; set; }
            public string magma_credit_shield_premium { get; set; }
            public decimal ltv { get; set; }
            public int tenure { get; set; }
            public decimal accounting_irr { get; set; }
            public decimal customer_irr { get; set; }
            public string payment_date { get; set; }
            public decimal emi { get; set; }
            public string emi_start_date { get; set; }
            public string last_emi_date { get; set; }
            public string residential_address { get; set; }
            public string city { get; set; }
            public string state { get; set; }
            public int pin_code { get; set; }
            public string office_business_address { get; set; }
            public string mobile_number { get; set; }
            public string asset_model { get; set; }
            public string asset_manufacturer { get; set; }
            public string dealer_code { get; set; }
            public string dealer { get; set; }
            public string source_employee { get; set; }
            public string source_code { get; set; }
            public string source_type { get; set; }
            public string customer_id { get; set; }
            public string asset_type { get; set; }
            public string asset_category { get; set; }
            public int year_of_manufacture { get; set; }
            public string chasis_number { get; set; }
            public string registration_number { get; set; }
            public string engine_number { get; set; }
            public string sourcing_channel { get; set; }
            public string employee_number { get; set; }
            public string employee_name { get; set; }
            public string referral_code { get; set; }
            public string referral_name { get; set; }
            public string referral_bp_type { get; set; }
            public string sourcing_rm_name { get; set; }
            public string dst_code { get; set; }
            public string dst_name { get; set; }
            public string cre_code { get; set; }
            public string cre_name { get; set; }
            public int moratorium_days { get; set; }
            public string moratorium_type { get; set; }
            public int moratorium_in_month { get; set; }
            public string pan { get; set; }
            public string aadhar_no { get; set; }
            public string driving_licence { get; set; }
            public string voter_id { get; set; }
            public string occupation_type { get; set; }
            public string employer_name { get; set; }
            public string organization_name { get; set; }
            public string employement_type { get; set; }
            public string industry_name { get; set; }
            public string sub_industry_name { get; set; }
            public string major_occupation { get; set; }
            public string nominee_name { get; set; }
            public string relationship { get; set; }
            public string nominee_dob { get; set; }
            public string customer_gst_no { get; set; }
            public string customer_category_code { get; set; }
            public string other_bureau_score { get; set; }
            public string cibil_score { get; set; }
            public string inventory_type { get; set; }
            public decimal body_funding_cost { get; set; }
            public int moratorium { get; set; }
            public string global_customer_no { get; set; }
            public int product_id { get; set; }
        }


    public class PaymentCancelProperties1
    {
        public string loan_id { get; set; }
        public string payment_cancel_id { get; set; }

    }
    public class PaymentCancelProperties
    {
        public string loan_id { get; set; }
        public string application_id { get; set; }
        public string loan_date { get; set; }
        public string customer_name { get; set; }
        public string address { get; set; }
        public string age { get; set; }
        public string dob { get; set; }
        public string gender { get; set; }
        public string dealer_name { get; set; }
        public string nominee_name { get; set; }
        public string nominee_dob { get; set; }
        public string nominee_gender { get; set; }
        public string relation_name { get; set; }
        public string sum_assured_tenure { get; set; }
        public string sum_assured_amt { get; set; }
        public string premium_amt { get; set; }
        public string bank_name { get; set; }
        public string bnk_account_no { get; set; }
        public string ifsc_code { get; set; }
        public string sub_acc { get; set; }
        public string enter_by { get; set; }
        public string enter_date { get; set; }
        public string enter_name { get; set; }
        public string status { get; set; }
        public string product_id { get; set; }
        public string state_name { get; set; }
        public string payment_cancel_id { get; set; }
        public string utr_no { get; set; }
        public string remarks { get; set; }
        public string payment_mode { get; set; }
        public string cancel_reason { get; set; }
        public string cancel_id { get; set; }
        public string check_ref_no { get; set; }



    }



    public class GetPaymentCancelProperties
    {
        public string loan_id { get; set; }
        public string application_id { get; set; }
        public string loan_date { get; set; }
        public string customer_name { get; set; }
        public string address { get; set; }
        public string age { get; set; }
        public string dob { get; set; }
        public string gender { get; set; }
        public string dealer_name { get; set; }
        public string nominee_name { get; set; }
        public string nominee_dob { get; set; }
        public string nominee_gender { get; set; }
        public string relation_name { get; set; }
        public string sum_assured_tenure { get; set; }
        public string sum_assured_amt { get; set; }
        public string premium_amt { get; set; }
        public string bank_name { get; set; }
        public string bnk_account_no { get; set; }
        public string ifsc_code { get; set; }
        public string sub_acc { get; set; }
        public string enter_by { get; set; }
        public string enter_date { get; set; }
        public string enter_name { get; set; }
        public string status { get; set; }
        public string product_id { get; set; }
        public string state_name { get; set; }
        public string payment_cancel_id { get; set; }
        public string utr_no { get; set; }
        public string remarks { get; set; }
        public string payment_mode { get; set; }
        public string cancel_reason { get; set; }
        public string approved_by { get; set; }
        public string approved_date { get; set; }
        public string approval_remark { get; set; }
        public string approver_name { get; set; }
        public string cancel_id { get; set; }


    }

    public class GetPaymentCancel1Properties
    {
        public string loan_id { get; set; }
        public string application_id { get; set; }
        public string loan_date { get; set; }
        public string customer_name { get; set; }
        public string address { get; set; }
        public string age { get; set; }
        public string dob { get; set; }
        public string gender { get; set; }
        public string dealer_name { get; set; }
        public string nominee_name { get; set; }
        public string nominee_dob { get; set; }
        public string nominee_gender { get; set; }
        public string relation_name { get; set; }
        public string sum_assured_tenure { get; set; }
        public string sum_assured_amt { get; set; }
        public string premium_amt { get; set; }
        public string bank_name { get; set; }
        public string bnk_account_no { get; set; }
        public string ifsc_code { get; set; }
        public string sub_acc { get; set; }
        public string enter_by { get; set; }
        public string enter_date { get; set; }
        public string enter_name { get; set; }
        public string status { get; set; }
        public string product_id { get; set; }
        public string state_name { get; set; }
        public string request_id { get; set; }
        public string utr_no { get; set; }
        public string remarks { get; set; }
        public string paymode { get; set; }
        public string approved_by { get; set; }
        public string approved_date { get; set; }
        public string approval_remark { get; set; }
        public string approver_name { get; set; }


    }


    public class PaymentCancelSearchProperties
    {
       
            public string loan_id { get; set; }
            public string application_id { get; set; }
            public string loan_date { get; set; }
            public string customer_name { get; set; }
        public string state_name { get; set; }

        public string address { get; set; }
            public string age { get; set; }
            public string dob { get; set; }
            public string gender { get; set; }
            public string dealer_name { get; set; }
            public string nominee_name { get; set; }
            public string nominee_dob { get; set; }
            public string nominee_gender { get; set; }
            public string relation_name { get; set; }
            public string sum_assured_tenure { get; set; }
            public string sum_assured_amt { get; set; }
            public string premium_amt { get; set; }
            public string bank_name { get; set; }
            public string bnk_account_no { get; set; }
            public string ifsc_code { get; set; }
            public string paymode { get; set; }
            public string sub_acc { get; set; }
            public string remarks { get; set; }
            public string enter_by { get; set; }
            public string enter_date { get; set; }
            public string send_back { get; set; }
            public string approved_by { get; set; }
            public string approved_date { get; set; }
            public string approval_remark { get; set; }
            public string request_id { get; set; }
            public string enter_name { get; set; }
            public string approver_name { get; set; }
            public string trans_id { get; set; }
            public string status { get; set; }
            public string product_id { get; set; }
        }

   public class PaymentStatusProperties
    {
        public string payment_status { get; set; }

    }

    public class DatewisereportProperties
    {
        public string loan_id { get; set; }
        public string product_name { get; set; }
        public string premium_amt { get; set; }
        public string batch_id { get; set; }

    }

    public class ProductsProperties
    {
        public string product_name { get; set; }
        public string product_id { get; set; }

    }

    public class BankdetailsProperties
    {
        public string loan_id { get; set; }

        public string bank_name { get; set; }
        public string dealer_name { get; set; }

        public string BNK_ACCOUNT_NO { get; set; }
        public string ifsc_code { get; set; }
    }
    }
