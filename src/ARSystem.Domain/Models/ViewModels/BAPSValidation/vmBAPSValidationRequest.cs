using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Domain.Models.ViewModels.BAPSValidation
{
    public class vmBAPSValidationRequest
    {
        public string SONumber { get; set; }
        public int SIRO { get; set; }
        public int MstBapsTypeID { get; set; }
        public bool? IsSplitBill { get; set; }
        public bool? IsAmountApproval { get; set; }
        public long? trxARSONumberGroupID { get; set; }
        public BAPSHeader? BAPSHeader { get; set; }
        public BAPSInformation? BAPSInformation { get; set; }
        public SplitBillDetail? SplitBillDetail { get; set; }
        public FirstInvoice? FirstInvoice { get; set; }
        public IFormFile DocumentBAPS { get; set; }
    }
}

public class BAPSHeader
{
    public int? ProductID { get; set; }
    public string? CustomerID { get; set; }
    public string? CompanyID { get; set; }
}

public class BAPSInformation
{
    public string? BAPSNumber { get; set; }
    public string? SiteIDCustomer { get; set; }
    public string? SiteNameCustomer { get; set; }
    public int? mstBAPSPowerTypeID { get; set; }
    public int? STIPID { get; set; }
    public string? SiteID { get; set; }
    public DateTime? BAPSDate { get; set; }
    public DateTime? StartFreeRent { get; set; }
    public DateTime? EndFreeRent { get; set; }
    public DateTime? StartLeaseDate { get; set; }
    public DateTime? EndLeaseDate { get; set; }
    public string? Remark { get; set; }
}

public class FirstInvoice
{
    public int? mstRAInvoiceTermTypeID { get; set; }
    public string? mstCompanyInvoiceID { get; set; }
    public string? mstCustomerInvoiceID { get; set; }
    public DateTime? FirstInvoiceStartDate { get; set; }
    public DateTime? FirstInvoiceEndDate { get; set; }
    public string? RequestNumberBasic { get; set; }
    public string? RequestNumberOM { get; set; }
    public DateTime? OASignDate { get; set; }
    public string? OANumber { get; set; }
    public string? BaseLeaseCurrency { get; set; }
    public string? BaseLeaseFOCurrency { get; set; }
    public decimal? BaseLeasePrice { get; set; }
    public decimal? BaseLeasePriceFO { get; set; }
    public int? DistanceCommercial { get; set; }
    public string? ServiceCurrency { get; set; }
    public decimal? ServicePrice { get; set; }
    public bool? InstallationFee { get; set; }
    public decimal? InstallationAmount { get; set; }
    public bool? ProrateFormulation { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal? CustomTotalAmount { get; set; }
}

public class SplitBillDetail
{
    public DateTime? StartDateFirstBill { get; set; }
    public DateTime? EndDateFirstBill { get; set; }
    public DateTime? StartDateLastBill { get; set; }
    public DateTime? EndDateLastBill { get; set; }
    public decimal? InvoiceAmountFirstBill { get; set; }
    public decimal? InvoiceAmountLastBill { get; set; }
}