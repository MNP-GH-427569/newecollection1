using APIBaseClassLibrary.V1.Models.Response;
using ECOLLECTION.V1.Models.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using static GlobalValues.GlobalVariables;

namespace ECOLLECTION.V1.Models.Response
{
    public class ECollectionResponse : BaseResponse
    {
        public List<ECollectionProperties> ecollectionList { get; set; }

        //public string customer_name { get; set; }

        //public string loan_no { get; set; }

        //public string current_due { get; set; }
    }






    public class PostCollectionResponse : BaseResponse
    {

    }

    public class InsertCollectionRespose : BaseResponse
    {

    }




    public class EasyPayResponse : BaseResponse
    {
        public List<ECollectionProperties> ecollectionList { get; set; }
        public string customer_name { get; set; }

        public string loan_no { get; set; }

        public string current_due { get; set; }

    }







    public class LogResponse : BaseResponse
    {


    }


    public class Post1Response : BaseResponse
    {
        public string paymode { get; set; }
        public string ledger_id { get; set; }

        public string subledger_id { get; set; }
        public int duplicate_count { get; set; }
        public string formattedSysdate { get; set; }


    }

    public class Post2Response : BaseResponse
    {


    }



    public class ReinitiateResponse : BaseResponse
    {
        public List<ReinitiateProperties> reinitiateList { get; set; }



    }


}
