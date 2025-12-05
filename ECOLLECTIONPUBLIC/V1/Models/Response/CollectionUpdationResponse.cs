using APIBaseClassLibrary.V1.Models.Response;
using ECOLLECTIONPUBLIC.V1.Models.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ECOLLECTIONPUBLIC.V1.Models.Response
{
   
        public class CollectionUpdationResponse : BaseResponse
        {
            public List<CollectionUpdationProperties> collectionUpdationList { get; set; }

        }

        public class CollectionStatusResponse : BaseResponse
        {
        }
    
}
