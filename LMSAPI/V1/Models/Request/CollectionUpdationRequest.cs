using LMSAPI.V1.Models.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPI.V1.Models.Request
{
    public class CollectionUpdation1Request
    {
        public string loan_id { get; set; }

        public string from_date { get; set; }
        public string to_date { get; set; }
        public int flag { get; set; }

    }

    public class CollectionStatusRequest
    {
        public string loan_id { get; set; }

    }

    public class CollectionStatusUpdationRequest
    {
        public List<CollectionUpdationStatusProperties> collectionUpList { get; set; }


    }

    public class FCLRequest
    {
        public string loan_id { get; set; }

    }

}
