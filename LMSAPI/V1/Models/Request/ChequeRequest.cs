using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPI.V1.Models.Request
{
    public class ChequeRequest
    {
        public string Current_Application_Id { get; set; }
        public string Previous_Application_Id { get; set; }
        public string User_Id { get; set; }
   
    }
    public class PDCSwapRequest
    {
        public int firmId { get; set; }
        public int branchId { get; set; }
        public string loanId { get; set; }
        public int bankId { get; set; }
        public string userId { get; set; }
        public int productId { get; set; }
        public DateTime effectiveDt { get; set; }
       
        public int moduleId { get; set; }
        public string inputData { get; set; }
      

    }
    public class GetPDCByStatusRequest
    {
        public int flag { get; set; }
        public string loanId { get; set; }

    }
}
