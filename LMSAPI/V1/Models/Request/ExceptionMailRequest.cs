using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using static LMSAPI.V1.Models.Properties.ExceptionMailProperties;

namespace LMSAPI.V1.Models.Request
{
    //public class ExceptionMailRequest
    //{
    //    public List<GetMailReportsProperties> result { get; set; }
    //    public List<GetGroupProperties> groups { get; set; }
    //    public List<GetMailQueryProperties> querys { get; set; }
    //    public List<EmailListProperties> lists { get; set; }
    //}
    public class ExceptionMailRequest
    {
        public List<MailRequest>inputdata { get; set; }


        public List<GetMailReportsProperties> result { get; set; }
        public List<GetGroupProperties> groups { get; set; }
        public List<GetMailQueryProperties> querys { get; set; }
        public List<EmailListProperties> lists { get; set; }
        public List<DetailsProperties> list2{ get; set; }
        
    }

    public class ExceptionMailRequest1
    {
        public string Loan_id { get; set; }
        public int Product_id { get; set; }
        public decimal Amount { get; set; }
        public int collection_id { get; set; }

    }
    public class ExceptionMobileRequest
    {
        public List<MobileListProperties> list3 { get; set; }


    }

    public class SmsAndMailRequest
    {
        public int excel_id { get; set; }
    }



}
