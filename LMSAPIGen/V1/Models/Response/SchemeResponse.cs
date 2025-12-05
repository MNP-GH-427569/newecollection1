using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using APIBaseClassLibrary.V1.Models.Response;
using LMSAPIGen.V1.Models.Properties;

namespace LMSAPIGen.V1.Models.Response
{
    public class SchemeResponse:BaseResponse
    {
        public List<SchemeProperties> schemeList { get; set; }
        public List<ProductMasterProperties> productList { get; set; }
        public List<CommonMasterProperties> statusList { get; set; }
        public List<BranchMasterProperties> schemeBranchList { get; set; }
        public List<AssetCategoryProperties> schemeRestAssetCatList { get; set; }
        public List<AssetCategoryProperties> schemeAssetCatList { get; set; }
        public List<EmployerMasterProperties> schemeEmployerList { get; set; }
        public List<CommonMasterProperties> schemeEmpTypeList { get; set; }
        public List<PolicyProperties> schemePolicyList { get; set; }
        public List<CommonMasterProperties> schemeTypeList { get; set; }
        public List<CommonMasterProperties> typeofSchemeList { get; set; }
        public List<CommonMasterProperties> genderList { get; set; }
    }

    public class SchemeDetailsResponse : BaseResponse
    {
        public List<SchemeAsstCatProperties> schemeAssetList { get; set; }
        public List<SchemeBranchDetailsProperties> schemeBranchList { get; set; }
        public List<SchemeChargeProperties> schemeChargesList { get; set; }
        public List<SchemeEmployerProperties> schemeEmployerList { get; set; }
        public List<SchemeEmployementProperties> schemeEmploymentList { get; set; }
        public List<AssetCategoryProperties> schemeRestrAssetList { get; set; }  
        public List<PolicyProperties> schemePolicyList { get; set; }
        public List<SchemeOverdueProperties> schemeOverdueList { get; set; }
        public List<SchemePreClosureProperties> schemePreClosureList { get; set; }
        public List<SchemePrePartPaymentProperties> schemePrePartPymtList { get; set; }
        public List<SchemeChqBounceDtlProperties> schemeChqBounceDtlList { get; set; }
        public List<SchemeVerificationDetailsProperties> schemeVerificationList { get; set; }

        public List<SchemeOccupationProperties> schemeOccupationList { get; set; }

    }
}
