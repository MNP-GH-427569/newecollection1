using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LMSAPI.V1.Models.Response;
using DataAccessLibrary;
using Dapper;
using Microsoft.Extensions.Configuration;
using LMSAPI.V1.Models.Properties;
using static GlobalValues.GlobalVariables;
using LMSAPI.V1.Models.Request;
using System.Data;
using System.Text.RegularExpressions;
using LMSAPI.V1.Utilities;

namespace LMSAPI.V1.BLL
{
    public class PasswordManager
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
        public PasswordResponse changePassword (PasswordRequest passwordReq)
        {
            PasswordResponse passwordRes = new PasswordResponse();
            PassswordUtility objPassword = new PassswordUtility();
            try
            {

           
            string query = string.Empty;
            query = " select count(*) from user_master t where t.emp_code='"+ passwordReq.userID+ "'";
            int count = objDbConnectionHandler.GetRecord<int>(query, DbConnectionHandler.SQLMode.Query, null);
                if (count<1)
                {
                    passwordRes.status.flag = ProcessStatus.failed;
                    passwordRes.status.code = APIStatus.failed;
                    passwordRes.status.message = "Invalid Employee Code ";
                    return passwordRes;
                }
                Regex rgx = new Regex(@"^.*(?=.{8,})(?=.*\d)(?=.*[a-z])(?=.*[A-Z])(?=.*[!*@#$%^&+=]).*$");
                if( passwordReq.newPassword != passwordReq.confirmPassword)
                {
                    passwordRes.status.flag = ProcessStatus.failed;
                    passwordRes.status.code = APIStatus.failed;
                    passwordRes.status.message = "check confirm password ";
                    return passwordRes;
                }
                if( passwordReq.confirmPassword.Contains(passwordReq.userID))
                {
                    passwordRes.status.flag = ProcessStatus.failed;
                    passwordRes.status.code = APIStatus.failed;
                    passwordRes.status.message = "Not allowed Employee code in password ";
                    return passwordRes;
                }
                if(passwordReq.confirmPassword.Length<8|| passwordReq.confirmPassword.Length>12)
                {
                    passwordRes.status.flag = ProcessStatus.failed;
                    passwordRes.status.code = APIStatus.failed;
                    passwordRes.status.message = "Password length is minimum 8 char and maximum 12 char ";
                    return passwordRes;
                }
                if(!rgx.IsMatch(passwordReq.confirmPassword) )
                {
                    passwordRes.status.flag = ProcessStatus.failed;
                    passwordRes.status.code = APIStatus.failed;
                    passwordRes.status.message = "Password must contain at least 1 lower case letter, 1 upper case letter, 1 digit, 1 special character ";
                    return passwordRes;
                }
                if(!objPassword.CheckRepeatingSequence(passwordReq.confirmPassword))
                {

                    passwordRes.status.flag = ProcessStatus.failed;
                    passwordRes.status.code = APIStatus.failed;
                    passwordRes.status.message = "Number Sequence Not Allowed ";
                    return passwordRes;
                }
                query = "select CURRENT_PASSWORD,PASSWORD1,PASSWORD2,PASSWORD3,PASSWORD4 from PASSWORDHISTORY where EMPCODE='"+passwordReq.userID+"'";
                List<PasswordProperties> passwordList = objDbConnectionHandler.GetRecords<PasswordProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (passwordList.Count == 0)
                {
                    passwordRes.status.flag = ProcessStatus.failed;
                    passwordRes.status.code = APIStatus.failed;
                    passwordRes.status.message = "No Data Found ";
                    return passwordRes;
                }
                if((objPassword.Decrypt(passwordList[0].PASSWORD1)==null)|| (objPassword.Decrypt(passwordList[0].PASSWORD2) == null) || (objPassword.Decrypt(passwordList[0].PASSWORD3) == null) || (objPassword.Decrypt(passwordList[0].PASSWORD4) == null)&& (objPassword.Decrypt(passwordList[0].CURRENT_PASSWORD)!=null))

                {
                    passwordRes.status.flag = ProcessStatus.success;
                    passwordRes.status.code = APIStatus.success;
                    passwordRes.status.message = "You can reset your password without previous passwords ";
                    return passwordRes;
                }
                if ((objPassword.Decrypt(passwordList[0].CURRENT_PASSWORD)==passwordReq.confirmPassword)||(objPassword.Decrypt(passwordList[0].PASSWORD1) == passwordReq.confirmPassword)||(objPassword.Decrypt(passwordList[0].PASSWORD2) == passwordReq.confirmPassword)||(objPassword.Decrypt(passwordList[0].PASSWORD3) == passwordReq.confirmPassword)||(objPassword.Decrypt(passwordList[0].PASSWORD4) == passwordReq.confirmPassword))
                {
                    passwordRes.status.flag = ProcessStatus.failed;
                    passwordRes.status.code = APIStatus.failed;
                    passwordRes.status.message = "Old password is not allowed ";
                    return passwordRes;
                }
                string encryptPassword = objPassword.Encrypt(passwordReq.confirmPassword);
                List<string> _CMD = new List<string>();
                _CMD.Clear();
                _CMD.Add("update user_master t set t.password='"+ passwordReq.confirmPassword + "' where t.emp_code='"+ passwordReq.userID + "'");
                _CMD.Add("update passwordhistory t set t.password4 ='" + passwordList[0].PASSWORD3 + "',t.password3='" + passwordList[0].PASSWORD2 + "',t.password2='" + passwordList[0].PASSWORD1 + "',t.password1='" + passwordList[0].CURRENT_PASSWORD + "',t.current_password='" + encryptPassword + "', t.modifieddate=to_date(sysdate) where t.empcode='" + passwordReq.userID + "'");
                int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                if (result>0)
                {
                    passwordRes.status.flag = ProcessStatus.success;
                    passwordRes.status.code = APIStatus.success;
                    passwordRes.status.message = " Your Password Has been successfully Updated ";
                    return passwordRes;

                }
                else
                {
                    passwordRes.status.flag = ProcessStatus.failed;
                    passwordRes.status.code = APIStatus.failed;
                    passwordRes.status.message = "Updation Failed ";
                    return passwordRes;

                }

        


            }
            
            catch(Exception ex)
            {
                passwordRes.status.flag = ProcessStatus.failed;
                passwordRes.status.code = APIStatus.exception;
                passwordRes.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("ChangePassword", passwordReq.ToString(), ex.Message, null);

                return passwordRes;
            }

            //return passwordRes;
            
        }

    }
   
}
