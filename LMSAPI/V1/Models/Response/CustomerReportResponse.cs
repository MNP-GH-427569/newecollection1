using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;
using static GlobalValues.GlobalVariables;
using static GlobalValues.CustomerValidationMessages;
using LMSAPI.V1.Models.Properties;
using APIBaseClassLibrary.V1.Models.Response;


namespace LMSAPI.V1.Models.Response
{
    public class CustomerReportResponse : BaseResponse
    {
        public List<CustomerReportProperties> CustList;
    }
}
