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
    public class CustomerServiceUpdateRequest
    {
        [Required(ErrorMessage = "CUST_ID required")]
        [JsonProperty("CUST_ID")]
        public string CUST_ID { get; set; }

        [JsonProperty("First_Name")]
        public string First_Name { get; set; }

        [JsonProperty("Last_Name")]
        public string Last_Name { get; set; }

        [JsonProperty("Name")]
        public string Name { get; set; }


        [JsonProperty("ENTER_BY")]
        public string ENTER_BY { get; set; }

        
    }

    public class CustomerServiceCommunicationUpdateAuthorRequest
    {
        [Required(ErrorMessage = "CUST_ID required")]
        [JsonProperty("CUST_ID")]
        public string CUST_ID { get; set; }

        [JsonProperty("PRIMARY_EMAIL_ID")]
        public string PRIMARY_EMAIL_ID { get; set; }

        [JsonProperty("ALTERNATE_PHONE")]
        public string ALTERNATE_PHONE { get; set; }

        [JsonProperty("PrimaryPhone")]
        public string PRIMARY_PHONE { get; set; }

        [JsonProperty("COM_AUTHORIZED_BY")]
        public string COM_AUTHORIZED_BY { get; set; }


        [JsonProperty("Flag")]
        public string flag { get; set; }
    }

    ///////////////////////////
    public class GetCommunicationUpdateRequest
    {
        [Required(ErrorMessage = "CUST_ID Required")]
        [JsonProperty("CUST_ID")]
        public string CUST_ID { get; set; }
    }

    public class GetCustomerUpdatedDetailsRequest
    {
        [Required(ErrorMessage = "CUST_ID Required")]
        [JsonProperty("CUST_ID")]
        public string CUST_ID { get; set; }

    }

    public class GetCustomerAddressUpdateRequest
    {
        [Required(ErrorMessage = "CUST_ID Required")]
        [JsonProperty("CUST_ID")]
        public string CUST_ID { get; set; }
    }


    public class GetCommunicationBlk_UnblkRequest
    {
        [Required(ErrorMessage = "LOAN_ID required")]
        [JsonProperty("LOAN_ID")]
        public string LOAN_ID { get; set; }


    }


    ////////////////



    public class CustomerServiceUpdateAuthorRequest
    {
        [Required(ErrorMessage = "Customer_id is required")]

        [JsonProperty("CUST_ID")]
        public string CUST_ID { get; set; }

        [JsonProperty("First_Name")]
        public string First_Name { get; set; }

        [JsonProperty("Last_Name")]
        public string Last_Name { get; set; }

        [JsonProperty("Name")]
        public string Name { get; set; }


        [JsonProperty("Flag")]
        public string Flag { get; set; }

        [JsonProperty("Authorized_by")]
        public string Authorized_by { get; set; }




        //[JsonProperty("LOAN_ID")]
        //public string LOAN_ID { get; set; }

        //[JsonProperty("Flag")]
        //public string flag {get; set; }

        //[JsonProperty("Update_Flag")]
        //public string Update_Flag { get; set; }


    }


    public class CommunicationUpdateMakerRequest
    {
        [Required(ErrorMessage = "CUST_ID required")]
        [JsonProperty("CUST_ID")]
        public string CUST_ID { get; set; }

        [JsonProperty("PRIMARY_EMAIL_ID")]
        public string PRIMARY_EMAIL_ID { get; set; }

        [JsonProperty("ALTERNATE_PHONE")]
        public string ALTERNATE_PHONE { get; set; }

        [JsonProperty("PrimaryPhone")]
        public string PRIMARY_PHONE { get; set; }

        [JsonProperty("ENTER_BY")]
        public string ENTER_BY { get; set; }
    }

    public class CommunicationBlkUnblkRequest
    {
        [Required(ErrorMessage = "LOAN_ID required")]
        [JsonProperty("LOAN_ID")]
        public string LOAN_ID { get; set; }

        [JsonProperty("CUSTOMER_NAME")]
        public string CUSTOMER_NAME { get; set; }

        [JsonProperty("ACTION")]
        public string ACTION { get; set; }

        [JsonProperty("COMMUNICATION_TYPE")]
        public string COMMUNICATION_TYPE { get; set; }

        [JsonProperty("REASON")]
        public string REASON { get; set; }

        [JsonProperty("REMARKS")]
        public string REMARKS { get; set; }

        [JsonProperty("ENTERED_BY")]
        public string ENTERED_BY { get; set; }


        

    }

    

    public class CommunicationBlkUnblkAuthorRequest
    {
        [Required(ErrorMessage = "LOAN_ID required")]
        [JsonProperty("LOAN_ID")]
        public string LOAN_ID { get; set; }

        [JsonProperty("CUSTOMER_NAME")]
        public string CUSTOMER_NAME { get; set; }

        [JsonProperty("ACTION")]
        public string ACTION { get; set; }

        [JsonProperty("COMMUNICATION_TYPE")]
        public string COMMUNICATION_TYPE { get; set; }

        [JsonProperty("REASON")]
        public string REASON { get; set; }

        [JsonProperty("REMARKS")]
        public string REMARKS { get; set; }

        [JsonProperty("flag")]
        public string flag { get; set; }

        [JsonProperty("AUTHORIZED_BY")]
        public string AUTHORIZED_BY { get; set; }

       



    }




}


    

