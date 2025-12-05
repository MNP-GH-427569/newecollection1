using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using APIBaseClassLibrary.V1.Models.Response;

namespace LMSAPIGen.V1.Models.Response
{
    public class AssetDetailResponse : BaseResponse
    {
        public List<AssetProperties> AssetList { get; set; }
    }
    public class AssetProperties
    {
        public string Loan_id { get; set; }
        public string Application_id { get; set; }
        public string Customer_id { get; set; }
        public string Customer_name { get; set; }
        public string Branch_id { get; set; }
        public string Branch_name { get; set; }
        public string Asset_id { get; set; }
        public string Asset_model_name { get; set; }
        public string Collateral_type { get; set; }
        public string Collateral_Subtype { get; set; }
        public string Manufacture_year { get; set; }
        public string Asset_category_name { get; set; }
        public string Asset_description { get; set; }
        public int Repo_status { get; set; }
        public string Asset_cost { get; set; }
    }
}
