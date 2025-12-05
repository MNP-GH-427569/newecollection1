using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using APIBaseClassLibrary.V1.Models.Response;
using LMSAPI.V1.Models.Properties;

namespace LMSAPI.V1.Models.Response
{
    public class InactiveDealerResponse : BaseResponse
    {
        public List<InactivedealerProperties> dealerList { get; set; }
        public List<AccountSearchProperties> accountNoList { get; set; }
        public List<CountryProperties> countryList { get; set; }
        public List<VAPCategoryProperties> vapCategoryList { get; set; }
        public List<CommonMasterProperties> statusList { get; set; }
        public List<BankMasterProperties> bankList { get; set; }
        public List<CommonMasterProperties> gstTypeList { get; set; }
        public List<CommonMasterProperties> accTypeList { get; set; }
    }
}
