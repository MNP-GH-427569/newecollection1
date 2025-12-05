using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using APIBaseClassLibrary.V1.Models.Response;
using LMSAPIGen.V1.Models.Properties;

namespace LMSAPIGen.V1.Models.Response
{
    public class CAMReportResponse : BaseResponse
    {
        public List<LoanTrackDtlProperties> loantrackdtlList;
        public List<NetWorthDtlProperties> netwrthdtlList;
        public List<LegalDtlProperties> legaldtlList;
        public List<CollSecDtlProperties> collsecdtlList;
        public List<BusiProfileProperties> busprofList;
        public List<ITRIncomeProperties> itrincList;
        public List<ITRProperties> itrList;
        public List<FinancialDataMonthProperties> finmonList;
        public List<FinancialDataProperties> findtlList;
        public List<LoanDtlProperties> loandtlList;
        public List<AddressProperties> addrdtlList;
        public List<AddressProperties> addrdtllList;
        public List<CustProfileProperties> profdtlList;
        public List<BankAccDataProperties> bankaccList;
        public List<CashFlowProperties> cashFlowList;
        public List<QuotationProperties> QuotationList;
    }
    public class CollateralSecResponse : BaseResponse
    {
        public List<CollSecDtlProperties> collsecdtlList;
    }
    public class LoanTrackDtlResponse : BaseResponse
    {
        public List<LoanTrackDtlProperties> loantrackdtlList;
    }
    public class NetWorthDtlResponse : BaseResponse
    {
        public List<NetWorthDtlProperties> netwrthdtlList;
    }
    public class ITRDtlsResponse : BaseResponse
    {
        public List<ITRIncomeProperties> itrincList;
        public List<ITRProperties> itrList;
    }
    public class LegalDtlResponse : BaseResponse
    {
        public List<LegalDtlProperties> legaldtlList;
    }
    public class BusiProfileResponse : BaseResponse
    {
        public List<BusiProfileProperties> busprofList;
    }
    public class FinancialDataResponse : BaseResponse
    {
        public List<FinancialDataMonthProperties> finmonList;
        public List<FinancialDataProperties> findtlList;
    }


}
