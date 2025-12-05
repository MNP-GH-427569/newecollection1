using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using APIBaseClassLibrary.V1.Models.Response;
using LMSAPIGen.V1.Models.Properties;

namespace LMSAPIGen.V1.Models.Response
{
    public class DisbursementDBResponse : BaseResponse
    {
        public List<DisbursementDBProperties> disbDBList;
        public List<DisbursementDBProperties> dueList;
        public List<DisbursementDBProperties> collList;
        public List<DisbursementDBProperties> bucketList;
    }
    public class BucketDBResponse : BaseResponse
    {
        public List<BucketDBproperties> bucketDBList;
    }
}
