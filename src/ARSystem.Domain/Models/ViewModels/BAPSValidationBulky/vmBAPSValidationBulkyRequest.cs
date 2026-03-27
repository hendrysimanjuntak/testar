using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Domain.Models.ViewModels.BAPSValidationBulky
{
    public class vmBAPSValidationBulkyRequest
    {
        public long? trxARSONumberGroupID { get; set; }
        public int SIRO { get; set; }
        public int BAPSTypeID { get; set; }
        public int? ProductID { get; set; }
        public string? CustomerID { get; set; }
        public string? CompanyID { get; set; }
        public string? SODatasJson { get; set; } 
        public string? DetailJson { get; set; }
        public List<BulkySONumber>? SODatas { get; set; } 
        public BAPSDetail? Detail { get; set; }
        // File IFormFile
        public IFormFile? DocumentBAPS { get; set; }
    }

    public class BulkySONumber
    {
        public string? SONumber { get; set; }
        public string? SiteID { get; set; }
        public string? SiteIDCustomer { get; set; }
        public string? SiteNameCustomer { get; set; }
        public int? STIPID { get; set; }
    }

    public class BAPSDetail
    {
        // BAPS information
        public DateTime? StartLeaseDate { get; set; }
        public DateTime? EndLeaseDate { get; set; }
        public DateTime? BAPSDate { get; set; }
        public string? Remark { get; set; }
        public string? BAPSNo { get; set; }

        // Invoice information
        public int? InvoiceTermTypeID { get; set; }
        public string? CompanyInvoiceID { get; set; }
        public string? CustomerInvoiceID { get; set; }

        public DateTime? FirstInvoiceStartDate { get; set; }
        public DateTime? FirstInvoiceEndDate { get; set; }

        // Finance
        public string? BaseLeaseCurrency { get; set; }
        public string? ServiceCurrency { get; set; }
        public decimal? BaseLeasePrice { get; set; }
        public decimal? ServicePrice { get; set; }
        public decimal? TotalAmount { get; set; }
    }
}
