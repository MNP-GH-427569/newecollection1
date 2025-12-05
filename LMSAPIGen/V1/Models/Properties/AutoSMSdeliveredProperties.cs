using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPIGen.V1.Models.Properties
{
    public class AutoSMSdeliveredProperties
    {

        public string loan_id { get; set; }
        public string primary_phone { get; set; }
        public string due_date { get; set; }
        public int installment_amount { get; set; }
    }
}
