using APIBaseClassLibrary.V1.Models.Response;
using ECOLLECTIONPUBLIC.V1.Models.Properties;
using System.Collections.Generic;

namespace ECOLLECTIONPUBLIC.V1.Models.Response
{
    public class InsertTknResponse: BaseResponse
    {
        public List<InsertTknProperties> tkn { get; set; }

    }
}
