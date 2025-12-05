using APIBaseClassLibrary.V1.Models.Response;
using LMSAPIGen.V1.Models.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPIGen.V1.Models.Response
{
    public class WelcomeLetterResponse: BaseResponse
    {
        public List<InstallmentScheduleProperties> installmentSchList { get; set; }
        public List<CustomerDetailsProperties> customerDtlsList { get; set; }
        public List<InstallmentDtlProperties> instDetailsList { get; set; }
        public WLDataPropeties propeties { get; set; }
        public int duplicateNoc { get; set; }
        public int preclosureAfter { get; set; }
        public int preclosureWithin { get; set; }
        public int postDatedCheques { get; set; }
        public int chequeDishonor { get; set; }
        public int fieldvisitCharge { get; set; }
        public string actualpaymentDue { get; set; }
       
    }
   
}
