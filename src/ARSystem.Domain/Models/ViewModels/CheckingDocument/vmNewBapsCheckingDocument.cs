using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Domain.Models.ViewModels.CheckingDocument
{
    public class vmNewBapsCheckingDocument
    {
        public string CustomerID { get; set; }
        public string SoNumber { get; set; }
        public string SiteID { get; set; }
        public string Action { get; set; }
        public string MstRAActivityID { get; set; }
        public string Remarks { get; set; }
        public string ValidationRemarks { get; set; }
        public string ValidationAction { get; set; }
        public int SIRO { get; set; }
        public int PowerType { get; set; }
        public int BapsType { get; set; }
        public string CompanyAlias { get; set; }
        public DocumentCheck[] DocumentCheck { get; set; }
        public EmailBodyData? Email { get; set; }
    }

    public class DocumentCheck
    {
        public int DocumentId { get; set; }
        public string SoNumber { get; set; }
        public byte CheckListType { get; set; }
        public string CheckListName { get; set; }
        public string Remark { get; set; }
    }

    public class EmailBodyData
    {
        public string? SONumber { get; set; }
        public string? CustomerSiteID { get; set; }
        public string? CustomerSiteName { get; set; }
        public string? CustomerName { get; set; }
        public string? Company { get; set; }
        public string? Product { get; set; }
        public string? StatusName { get; set; }
        public string? Remark { get; set; }
    }
}
