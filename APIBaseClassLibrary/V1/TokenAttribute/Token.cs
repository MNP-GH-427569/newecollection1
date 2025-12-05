using DataAccessLibrary;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using static GlobalValues.GlobalVariables;
using DataAccessLibrary;
using Dapper;
namespace APIBaseClassLibrary.V1.TokenAttribute
{
    public class Token 
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
        public bool isValidToken(string userContextObj)
        {
            bool isValidToken = false;
            objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                DynamicParameters param1 = new DynamicParameters();
                param1.Add("var_token", userContextObj, DbType.String, ParameterDirection.Input, 500);
                param1.Add("var_otp_duration", (int)Durations.LoginOTP, DbType.Decimal, ParameterDirection.Input);
                param1.Add("out_status", null, DbType.Decimal, ParameterDirection.Output,500);
                objDbConnectionHandler.ExecuteNonQuery("proc_ValidateToken", DbConnectionHandler.SQLMode.StoredProcedure, param1);
                string strings = param1.Get<string>("OutputMessage").ToString();
                if (strings == "1")
                {
                    isValidToken = true;
                }
            }
            catch (Exception ex)
            {
                isValidToken = false;
            }
            return isValidToken;
        }
    }
}
