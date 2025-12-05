using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using static GlobalValues.CustomerValidationMessages;

namespace LMSAPIGen.V1.Models.Request
{
    public class ApplicationDocumentsEntryRequest
    {
        [Required(ErrorMessage = Required.applicationId)] 
        [Range(1000, int.MaxValue, ErrorMessage = Invalid.applicationId)]
        public int ApplicationID { get; set; }
        [Required(ErrorMessage = Required.enterBy)]
        [RegularExpression(@"^[a-zA-Z0-9]+$", ErrorMessage = Invalid.enterBy)]
        public string EnterBy { get; set; }
        public List<Documents> Documents { get; set; }
        public List<DocumentsSendBack> DocumentsSendBack { get; set; }
        public int functionID { get; set; }

        public int ProductID { get; set; }
        public int firmId { get; set; }
    }

    public class Documents
    {
        [Required(ErrorMessage = Required.documentId)]
        [Range(0, 999, ErrorMessage = Invalid.documentId)]
        public int DocumentId { get; set; }
        [Required(ErrorMessage = Required.documentType)]
        [Range(1, 99999, ErrorMessage = Invalid.documentId)]
        public int DocumentType { get; set; }
        [Required(ErrorMessage = Required.description)]
        [RegularExpression(@"^([a-zA-Z0-9\s]*)+$", ErrorMessage = Invalid.description)]
        public string Description { get; set; }
        [Required(ErrorMessage = Required.document)]
        public string Document { get; set; }
        [Required(ErrorMessage = Required.fileType)]
        [RegularExpression(@"^([a-zA-Z.]*)+$", ErrorMessage = Invalid.fileType)]
        public string DocExtension { get; set; }
        [Required(ErrorMessage = Required.receivedDate)]
        [DataType(DataType.Date, ErrorMessage = Invalid.receivedDate), DisplayFormat(DataFormatString = "{0:MM/dd/yyyy}", ApplyFormatInEditMode = true)]
        public DateTime ReceivedDate { get; set; }
        [Required(ErrorMessage = Required.madatoryFlag)]
        [RegularExpression(@"^[Y|N]{1}$", ErrorMessage = Invalid.madatoryFlag)]
        public string Mandatory { get; set; }
        public char ApplicantType { get; set; }

        public string docStatus { get; set; }
        public string docremarks { get; set; }
        //[Required(ErrorMessage = Required.customerId)]
        // [RegularExpression("^[0-9]+$", ErrorMessage = Invalid.customerId)]
        public string custId { get; set; }
        public int isPOA { get; set; }
        public int isPOI { get; set; }
        public int isOthers { get; set; }
        public string IsOriginal { get; set; }
    }

    public class DocumentsSendBack
    {
        // [Required(ErrorMessage = Required.documentId)]
        //[Range(0, 999, ErrorMessage = Invalid.documentId)]
        public int DocumentId { get; set; }
        public int DocumentNo { get; set; }
        public int DocumentType { get; set; }
        public string docStatus { get; set; }
        public string docremarks { get; set; }
    }
}
