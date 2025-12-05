using Microsoft.AspNetCore.Mvc.ModelBinding;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace ECOLLECTIONPUBLIC.V1.Models.Request
{
    public class ECollectionRequest
    {
        [Required(ErrorMessage = "The 'loan_id' field is required.")]
        public string loan_id { get; set; }
    }



    public class PostCollectionRequest
        {
        [Required(ErrorMessage = "The 'receipt_date' field is required.")]

        public string receipt_date { get; set; }
        [Required(ErrorMessage = "The 'loan_id' field is required.")]

        public string loan_id { get; set; }
        [Required(ErrorMessage = "The 'collection_amount' field is required.")]

        public string collection_amount { get; set; }
        [Required(ErrorMessage = "The 'customer_name' field is required.")]

        public string customer_name { get; set; }
        [Required(ErrorMessage = "The 'trans_id' field is required.")]

        public string trans_id { get; set; }







        }

    public class LogRequest
    {
        public string loan_id { get; set; }

        public string receipt_date { get; set; }

        public string collection_amount { get; set; }

        public string customer_name { get; set; }

        public string trans_id { get; set; }
        public string payment_dtls { get; set; }
        public string status { get; set; }



    }




}

