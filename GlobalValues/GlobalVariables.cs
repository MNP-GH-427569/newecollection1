using System;
using System.Collections.Generic;

namespace GlobalValues
{
    public class GlobalVariables
    {

        public enum ProcessStatus
        {
            success = 1,
            failed = 0
        }
        public enum LoginStatus
        {
            validUser = 1,
            inValidUser = 0

        }
        public enum APIStatus
        {
            success = 1,
            failed = 0,
            exception = 2,
            pagenotfound = 4,
            internalexception = 5,
            invalidParameter = 6,
            invalidParameterValue = 7,
            no_Data_Found = 9,
            faileTOGenerateToken = 10,
            validationFailed = 11,
            alreadyExist = 12,
            alert=3
        }
        public enum Durations
        {
            LoginOTP = 30,
            Token = 30,
        }

        public class ResponseStatus
        {
            public ProcessStatus flag { get; set; }
            public APIStatus code { get; set; }
            public string message { get; set; }
            public string timeStamp { get; set; }
        }
        public enum LoginFormMode
        {
            Login = 1,
            Add_Inventory = 2,
            GL1_Verification = 3,
            GL2_Verification = 4,
            ABH_Verification = 5,
            BH_Verification = 6,
            Repledge = 7,
            Settlement = 8,
            Inventory_Release = 9,
            FormK = 10,
            CashNeftDisburse = 11,
            MaxValue = 12
        }
        public class Constants
        {
            public static class Strings
            {
                public const string dateFormat = "dd-MMM-yyyy";
                public const string cashFormat = "#.00";
                public const string dateTimeFormat = "dd-MMM-yyyy hh:mm:ss";
                public const string nameFormat = @"^[a-zA-Z\s]+$";
                public const string numberFormat = "^[0-9]+$";
             
                public const string alphaNumericFormat = @"^[a-zA-Z0-9\s]*$";
                public const string genderFormat = @"^[M|F|O|A]{1}$";
                public const string panNoFormat = @"^[a-zA-Z]{5}[0-9]{4}[a-zA-Z]{1}$";
                public const string decimalFormat = @"^[0-9]\d{0,9}(\.\d{1,2})?%?$";
                public const string ifsccodeFormat = @"^[A-Za-z]{4}0[0-9]{6}$";
                public const string description = @"^[A-Za-z0-9]+([-_.+!*]+[A-Za-z0-9]+)*$";
            }

            public static class Ints
            {
                public const int rangeValidatorFrom_0 = 0;
                public const int rangeValidatorTo = int.MaxValue;
                public const int rangeValidatorFrom_1 = 1;
                public const int mobileNumberLength = 15;
                public const int nameLength = 50;
                public const int pinSerialLength = 6;
                public const int keyLength = 4;
                public const int custidLength = 16;
                public const int smsmessageLength = 160;
                public const int zeroOneMaxValue = 10;
            }
            public static class LoginFlags
            {
                public const int Flag_Success = 1;
                public const int Flag_Failed = 0;
                public const int Flag_NoMobileNumber = 2;
                public const int Flag_OTP_Sent = 3;
                public const int Flag_OTP_Already_Sent = 4;

            }
            public static class TokenStatus
            {

                public const int open = 1;
                public const int manualExpired = 0;
                public const int autoExpired = 2;
            }
            public enum SMSAccMode
            {
                normal = 1,
                transactionsms = 2,
                OtpSms = 3
            }
        }
    }
}
