using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPIGen.V1.Models.Properties
{
    public class WLDataPropeties
    {
        public int APPLICATION_ID { get; set; }
        public string INT_RATE_TYPE { get; set; }
        public string repayment_frequency { get; set; }
        public int adv_inst { get; set; }
        public string loan_status { get; set; }
        public string installment_type { get; set; }
        public string product_name { get; set; }
        public int no_of_adv_installments { get; set; }
        public decimal adv_amount { get; set; }
    }
}
