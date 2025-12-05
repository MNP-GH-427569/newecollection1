using APIBaseClassLibrary.V1.Models.Response;
using LMSAPIGen.V1.Models.Properties;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPIGen.V1.Models.Response
{
    public class ExpenseEntryResponse : BaseResponse
    {
        public dynamic output_message { get; set; }
        public List<ExpenseEntryProperties> expenseProperties { get; set; }
    }

   
}
