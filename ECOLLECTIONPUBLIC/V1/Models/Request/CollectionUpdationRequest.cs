using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ECOLLECTIONPUBLIC.V1.Models.Request
{
    public class CollectionUpdationRequest
    {
        public class CollectionUpdation1Request
        {
            public string from_date { get; set; }
            public string to_date { get; set; }

        }

        public class CollectionStatusRequest
        {
            public string loan_id { get; set; }

        }
    }
}
