using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPI.V1.Models.Properties
{
    public class CustomerModifyProperties
    {
        public string TYPE_OF_CHANGE { get; set; }
        public string APPLICANTTYPE { get; set; }
        public string NAME { get; set; }
        public string ADDRESS_TYPE { get; set; }
        public string HOUSE_NAME { get; set; }
        public string ADDRESS_LINE_2 { get; set; }
        public string ADDRESS_LINE_3 { get; set; }
        public string ADDRESS_LINE_4 { get; set; }
        public string PINCODE { get; set; }
        public string POSTOFFICE { get; set; }
        public string DISTRICT_NAME { get; set; }
        public string STATE_NAME { get; set; }
        public string MOBILE_PHONE { get; set; }
        public string DOCUMENT_NO { get; set; }
        public byte[] ATTACHEMENT { get; set; }
        public string attachement_Ext { get; set; }
        public string IDENTITY_TYPE { get; set; }
        public string loan_id { get; set; }
    }
}
