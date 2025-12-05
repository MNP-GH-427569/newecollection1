using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using static GlobalValues.GlobalVariables;
using static GlobalValues.CustomerValidationMessages;
using Newtonsoft.Json;

namespace LMSAPI.V1.Models.Request
{
    public class PasswordRequest
    {
        [Required(ErrorMessage = "User ID is required")]
        [JsonProperty("userID")]
        public string userID { get; set; }

        [Required(ErrorMessage = "Old password is required")]
        [JsonProperty("oldPassword")]
        public string oldPassword { get; set; }

        [Required(ErrorMessage = "New Password is required")]
        [JsonProperty("newPassword")]
        public string newPassword { get; set; }

        [Required(ErrorMessage = "Confirm Password is required")]
        [JsonProperty("confirmPassword")]
        public string confirmPassword { get; set; }




    }
}
