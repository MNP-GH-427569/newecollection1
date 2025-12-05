using System;
using System.Collections.Generic;
using System.Text;

namespace GlobalValues
{
    public class GlobalValidationMessages
    {

    }
        public static class CustomerValidationMessages
        {
            public static class Required
            {
                public const string firmID = "firm id is required";
                public const string branchID = "branch id is required";
                public const string userID = "user id is required";

               // public const string status = "Status is required";
                public const string code = "Code is required";
                public const string loanAmount = "Loan amount is required";
                public const string durat = "Duration is required";
                public const string tenure = "Tenure is required";
                public const string ROI = "ROI is required";
                public const string intType = "Interest type is required";
                public const string loanType = "Loan type is required";
                public const string collType = "Collection type is required";


                public const string State = "State is required";
                public const string CommonDataType = "Common data type is required";
                public const string Product = "Product is required";
                public const string Charges = "Charges is required";
                public const string LoanClassification = "Loan Classification is required";
                public const string Customer = "Customer is required";
                public const string LoanNo = "Loan No is required";
                public const string AccountNo = "Account No is required";
                public const string Country = "Country is required";
                public const string EnteredBy = "Entered by is required";
                public const string siganture = "signature is required";
                public const string empCode = "Employee code  is required";
                public const string token = "Token is required";
                public const string mobileNo = "Mobile number is required";
                public const string otp = "OTP is required";
                public const string loginKey = "login key is required";
                public const string signature = "signature is required";
                public const string Message = "Message is required";
                public const string smsaccountType = "Sms account type is required";
                public const string transactionFlag = "Transaction flag is required";

            #region "Application"
            public const string applicationStatus = "Application status is required";
            public const string applicationId = "Application id is required";
            public const string enterBy = "Enter by is required";
            public const string flag = "Flag is required";
            public const string dayofWeek = "Day id is required";
            public const string slno = "Serial No is required";
            public const string status = "Call Prerefrence Status is required";
            public const string preferredLanguage = "Preferred language is required";
            public const string communicationMode = "Communication mode is required";
            #endregion

            #region"Documents"
            public const string documentId = "Document id is required";
            public const string documentType = "Document type is required";
            public const string description = "Description is required";
            public const string document = "Document is required";
            public const string fileType = "Description is required";
            public const string receivedDate = "Received date is required";
            public const string madatoryFlag = "Mandatory flag is required";
            public const string racknumber = "racknumber";
            public const string documentnumber = "documentnumber";
            #endregion
        }

        public static class Invalid
            {
                public const string firmID = "please use valid firm id";
                public const string branchID = "please use valid branch id";
                public const string userID = "please login to get valid user id";

                public const string duration = "please use valid duration";
                public const string loanType = "please use valid loan type";
                public const string roi = "please use valid roi";
                public const string loanamount = "please use valid loan amount";
                public const string tenure = "please use valid tenure";
                public const string inttype = "please use valid interest type";
                public const string colltype = "please use valid collection type";

                public const string State = "please use valid state";
                public const string Status = "please use valid status";
                public const string CommonDataType = "please use valid common datatype";
                public const string Product = "please use valid product";
                public const string Charges = "please use valid charges";
                public const string LoanClassification = "please use valid loan classification";
                public const string Customer = "please use valid customer";
                public const string AccountNo = "please use valid account no";
                public const string Country = "please use valid country id";

                public const string validDecimal = "Valid Decimal number with maximum 2 decimal places";
                public const string validName = "Length exceeds maximum";
                public const string empCode = "please use valid employee code";
                public const string mobileNo = "Mobile number must be numeric";
                public const string mobileNoLength = "Invalid mobile number";
                public const string otp = "Please use valid OTP";
                public const string MessageLength = "The Message max length should be 160 digits.";
                public const string smsaccountType = "Please use valid SMS Account type";
                public const string transactionFlag = "Please use valid transaction flag";

            #region "Application"
            public const string applicationId = "Please use valid application id";
            public const string custId = "Please use valid customer id";
            public const string applicationStatus = "Please use valid  application status";
            public const string enterBy = "Please use valid enter by";
            public const string flag = "Please use valid flag";
            public const string dayofWeek = "Please use valid day id";
            public const string callFromTime = "Please use valid call from time";
            public const string callToTime = "Please use valid  call to time";
            public const string noCallFromTime = "Please use valid do not call from time";
            public const string noCallToTime = "Please use valid do not call to time";
            public const string status = "Please use valid call prerefrence status";
            public const string slno = "Please use valid serial no";
            public const string preferredLanguage = "Please use valid preferred language";
            public const string communicationMode = "Please use valid communication mode";
            #endregion

            #region"Documents"
            public const string documentId = "Please use valid document id";
            public const string documentType = "Please use valid document type";
            public const string description = "Please use valid description";
            public const string fileType = "Please use valid file type";
            public const string receivedDate = "Please use valid received date";
            public const string madatoryFlag = "Please use valid mandatory flag";
            #endregion
        }
    }
        public static class DisbursementValidationMessages
        {
            public static class Required
            {
                public const string firmId = "Firm id is required";
                public const string branchId = "Branch id status id is required";
                public const string applicationId = "Application id is required";
                public const string enterBy = "Enter by is required";
                public const string paymentToType = "Payment to type is required";
                public const string paymentToId = "Instrument number is required";
                public const string instrumentNo = "Instrument number is required";
                public const string paymentamount = "Payment amount is required";
                public const string receivedAmount = "Received amount is required";
                public const string paymentMode = "Payment mode is required";
                public const string totalReceivedAmount = "Received amount is required";
                public const string instrumentDate = "Instrument date is required";
                public const string bankAccount = "Payment bank account is required";
                public const string refNumber = "Reference number[disbursement id] is required";
                public const string amount = "Disbursement amount is required";
            }
            public static class Invalid
            {
                public const string firmId = "Please use valid firm id";
                public const string branchId = "Please use valid branch id";
                public const string applicationId = "Please use valid application id";
                public const string enterBy = "Please use valid enter by";
                public const string paymentToId = "Please use valid instrument number";
                public const string paymentToType = "Please use valid payment to type C-Co- Applicant | D-Dealer | G-Guarator | P-Primary Customer ";
                public const string instrumentNo = "Please use valid instrument number";
                public const string paymentamount = "Please use valid payment amount";
                public const string receivedAmount = "Please use valid received amount";
                public const string paymentMode = "Please use valid payment mode";
                public const string totalReceivedAmount = "Please use valid received amount";
                public const string instrumentDate = "Please use valid instrument date";
                public const string bankAccount = "Please use valid payment bank account";
                public const string refNumber = "Please use valid reference number[disbursement id]";
                public const string amount = "Please use valid disbursement amount";
            }
        }
    

}
