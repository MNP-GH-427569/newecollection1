using DataAccessLibrary;
using LMSAPI.V1.Models;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Data;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using static GlobalValues.GlobalVariables;

namespace LMSAPI.V1.TokenManager
{
    public class JwtTokenManager
    {

        public string CreateToken(int branchID, string employeeID)
        {
            var tokenString = "";
            try
            {
                        var secretKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("myEncryptionKey@143#"));

                        var signinCredentials = new SigningCredentials(secretKey, SecurityAlgorithms.HmacSha256);
                        var claims = new List<Claim>
                            {
                            new Claim(ClaimTypes.Name, branchID + ",'" + employeeID+"',"+generateOTP())
                        };
                           var tokeOptions = new JwtSecurityToken(
                           issuer: "http://localhost:5000",
                           audience: "http://localhost:5000",
                           claims: claims,
                           notBefore: DateTime.Now,
                           signingCredentials: signinCredentials
                           );
                         tokenString = new JwtSecurityTokenHandler().WriteToken(tokeOptions);
            }
            catch (Exception e) { }

            return tokenString;
        }
        private string generateOTP()
        {
            int lenthofpass = 6;
            string allowedChars = "";
            allowedChars = "1,2,3,4,5,6,7,8,9,0,";
            char[] sep = new[] { ',' };
            string[] arr = allowedChars.Split(sep);
            string otpString = "";
            string temp = "";
            Random rand = new Random();
            for (int i = 0; i <= lenthofpass - 1; i++)
            {
                temp = arr[rand.Next(0, arr.Length)];
                otpString += temp;
            }
            return otpString;
        }
    }
}
