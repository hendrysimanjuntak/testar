using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Domain.Models.ViewModels.BAUKReview
{
    public class vmNewBapsBAUKReview
    {
        //public string CustomerID { get; set; }
        public string SONumber { get; set; }
        //public string SiteID { get; set; }
        public string Action { get; set; }
        //public string MstARActivityID { get; set; }
        public string? Remarks { get; set; }
        //public string ValidationRemarks { get; set; }
        //public string ValidationAction { get; set; }
        //public int SIRO { get; set; }
        //public int PowerType { get; set; }
        //public int BapsType { get; set; }
        //public string CompanyAlias { get; set; }
        public BAUKCheckList[]? DocumentCheck { get; set; }
        //public EmailBodyData? Email { get; set; }
        public BAUKReviewHardCopy? bAUKReviewHardCopy { get; set; }
    }

    public class BAUKCheckList
    {
        public int? DocumentId { get; set; }
        public int? CheckListType { get; set; }
        public string? Remark { get; set; }
    }

    //public class EmailBodyData
    //{
    //    public string? SONumber { get; set; }
    //    public string? CustomerSiteID { get; set; }
    //    public string? CustomerSiteName { get; set; }
    //    public string? CustomerName { get; set; }
    //    public string? Company { get; set; }
    //    public string? Product { get; set; }
    //    public string? StatusName { get; set; }
    //    public string? Remark { get; set; }
    //}

    public class BAUKReviewHardCopy
    {
        public string? PICReceive { get; set; }
        public DateTime? ReceiveDate { get; set; }
        public int? ActionID { get; set; }
        public string? Remark { get; set; }
    }
}
