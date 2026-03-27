using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Application.DTOs.Master
{
    public class mstDocumentTemplateDto
    {
        public int? ID { get; set; }
        public string? Module { get; set; }
        public string? DocumentName { get; set; }
        public string? VariableCode { get; set; }
        public string? Body { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string? UpdatedBy { get; set; }
        public bool? IsActive { get; set; }
        public int? MstCompanyGroupID { get; set; }
        public int? MstCompanyID { get; set; }
    }
}
