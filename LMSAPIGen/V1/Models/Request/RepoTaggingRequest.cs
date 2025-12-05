using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPI.V1.Models.Request
{
    public class CheckRquest
    {

        public string LOAN_ID { get; set; }
        public int flag { get; set; }

    }
        
    public class CheckrepRquest
    { 
      public string LOAN_ID { get; set; }
        public int Sale_Amnt { get; set; }
        public int flag { get; set; }


    }



}
