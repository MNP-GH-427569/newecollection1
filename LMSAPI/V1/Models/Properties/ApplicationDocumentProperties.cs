using MongoDB.Bson;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPI.V1.Models.Properties
{
    public class ApplicationDocumentProperties
    {
        public ObjectId Id { get; set; }
        public int DocumentNo { get; set; }
        public int ApplicationId { get; set; }
        public string Extension { get; set; }
        public byte[] Data { get; set; } 
        
    }
}
