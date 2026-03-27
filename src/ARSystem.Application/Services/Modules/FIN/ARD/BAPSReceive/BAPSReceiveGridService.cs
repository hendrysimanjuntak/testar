using System.Globalization;
using ARSystem.Application.Interfaces;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Application.Interfaces.Modules.FIN.ARD.BAPSReceive;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Models.ViewModels.FIN.BAPSReceive;
using ARSystem.Infrastructure.Data;
using Microsoft.Extensions.DependencyInjection;

namespace ARSystem.Application.Services.Modules.FIN.ARD.BAPSReceive
{
    public class BAPSReceiveGridService(IUnitOfWorkFactory unitOfWorkFactory, IServiceProvider serviceProvider, IApplicationContext applicationContext) : IBAPSReceiveGridService
    {
        public async Task<IEnumerable<vmBAPSReceiveGrid>> GetListWithSO(vmBAPSReceiveGrid filter)
        {
            List<vmBAPSReceiveGrid> dataFilter = new List<vmBAPSReceiveGrid>();
            foreach (var row in filter.SONumberList)
            {
                vmBAPSReceiveGrid data = new vmBAPSReceiveGrid();
                data.SONumber = row;
                dataFilter.Add(data);
            }
            var dataList = await serviceProvider.GetRequiredService<IvwBAPSReceiveService>().GetListAsync().ConfigureAwait(false);
            if (filter.mstCompanyInvoiceID != null)
            {
                dataList = dataList.Where(x => x.mstCompanyInvoiceID == filter.mstCompanyInvoiceID).ToList();
            }
            if (filter.mstCustomerInvoiceID != null)
            {
                dataList = dataList.Where(x => x.mstCustomerInvoiceID == filter.mstCustomerInvoiceID).ToList();
            }
            if (!string.IsNullOrEmpty(filter.StatusEquipment))
            {
                dataList = dataList.Where(x => x.StatusEquipment == filter.StatusEquipment).ToList();
            }
            if (!string.IsNullOrEmpty(filter.InvoiceType))
            {
                dataList = dataList.Where(x => x.InvoiceType == filter.InvoiceType).ToList();
            }
            if (!string.IsNullOrEmpty(filter.BapsType))
            {
                dataList = dataList.Where(x => x.BapsType == filter.BapsType).ToList();
            }
            if (!string.IsNullOrEmpty(filter.InvoiceTermType))
            {
                dataList = dataList.Where(x => x.InvoiceTermType == filter.InvoiceTermType).ToList();
            }
            if (!string.IsNullOrEmpty(filter.Product))
            {
                dataList = dataList.Where(x => x.Product == filter.Product).ToList();
            }
            if (!string.IsNullOrWhiteSpace(filter.StartDateInvoice))
            {
                if (DateTime.TryParseExact(filter.StartDateInvoice, "dd-MMM-yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime startDateInvoice))
                {
                    dataList = dataList.Where(x => x.StartDateInvoice.HasValue && x.StartDateInvoice.Value.Date >= startDateInvoice.Date).ToList();
                }
            }
            if (!string.IsNullOrWhiteSpace(filter.EndDateInvoice))
            {
                if (DateTime.TryParseExact(filter.EndDateInvoice, "dd-MMM-yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime endDateInvoice))
                {
                    dataList = dataList.Where(x => x.EndDateInvoice.HasValue && x.EndDateInvoice.Value.Date <= endDateInvoice.Date).ToList();
                }
            }
            if (!string.IsNullOrEmpty(filter.BAPSNumber))
            {
                dataList = dataList.Where(x => x.BAPSNumber != null && x.BAPSNumber.Contains(filter.BAPSNumber, StringComparison.OrdinalIgnoreCase)).ToList();
            }
            if (!string.IsNullOrWhiteSpace(filter.SubmitRTIStartDate) && !string.IsNullOrWhiteSpace(filter.SubmitRTIEndDate))
            {
                if (DateTime.TryParseExact(filter.SubmitRTIStartDate, "dd-MMM-yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime submitRTIStartDate)
                    && DateTime.TryParseExact(filter.SubmitRTIEndDate, "dd-MMM-yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime submitRTIEndDate))
                {
                    var startDate = submitRTIStartDate.Date;
                    var endDate = submitRTIEndDate.Date.AddDays(1);

                    dataList = dataList.Where(x =>
                    x.SubmitRTIDate >= startDate &&
                    x.SubmitRTIDate < endDate).ToList();
                }
            }
            if (!string.IsNullOrEmpty(filter.PONumber))
            {
                dataList = dataList.Where(x => x.PONumber != null && x.PONumber.Contains(filter.PONumber, StringComparison.OrdinalIgnoreCase)).ToList();
            }
            if (!string.IsNullOrEmpty(filter.SiteID))
            {
                dataList = dataList.Where(x => x.SiteID != null && x.SiteID.Contains(filter.SiteID, StringComparison.OrdinalIgnoreCase)).ToList();
            }
            //if (filter.IsFOC.HasValue)
            //{
            //    dataList = dataList.Where(x => x.IsFOC == filter.IsFOC).ToList();
            //}
            var raw = (from f in dataFilter
                       join d in dataList on f.SONumber equals d.SONumber into tempSONumb
                       from s in tempSONumb.DefaultIfEmpty()
                       select new
                       {
                           s,
                           f.SONumber
                       }).ToList();
            var validatedSONumb = raw.Select(x => new vmBAPSReceiveGrid
            {
                ID = x.s?.ID,
                logARActivityID = x.s?.logARActivityID,
                trxRABAPSValidationID = x.s?.trxRABAPSValidationID,
                SONumber = x.SONumber,
                SiteIDCustomer = x.s?.SiteIDCustomer,
                SiteID = x.s?.SiteID,
                SiteName = x.s?.SiteName,
                CompanyID = x.s?.CompanyID,
                CustomerID = x.s?.CustomerID,
                Product = x.s?.Product,
                BapsType = x.s?.BapsType,
                PowerType = x.s?.PowerType,
                LengthFO = x.s?.LengthFO,
                BAPSNumber = x.s?.BAPSNumber,
                PONumber = x.s?.PONumber,
                mstCompanyInvoiceID = x.s?.mstCompanyInvoiceID,
                mstCustomerInvoiceID = x.s?.mstCustomerInvoiceID,
                InvoiceType = x.s?.InvoiceType,
                InvoiceTermType = x.s?.InvoiceTermType,
                StartDateInvoice = x.s?.StartDateInvoice?.ToString("yyyy-MM-dd"),
                EndDateInvoice = x.s?.EndDateInvoice?.ToString("yyyy-MM-dd"),
                StartLeaseDate = x.s?.StartLeaseDate?.ToString("yyyy-MM-dd"),
                EndLeaseDate = x.s?.EndLeaseDate?.ToString("yyyy-MM-dd"),
                DismantleDate = x.s?.DismantleDate?.ToString("yyyy-MM-dd"),
                SubmitRTIDate = x.s?.SubmitRTIDate?.ToString("yyyy-MM-dd"),
                PPHType = x.s?.PPHType,
                IsLossPPN = x.s?.IsLossPPN,
                Currency = x.s?.Currency,
                BasicPrice = x.s?.BasicPrice,
                MaintenancePrice = x.s?.MaintenancePrice,
                Amount = x.s?.Amount,
                PPNAmount = x.s?.PPNAmount,
                LossPPNAmount = x.s?.LossPPNAmount,
                StatusEquipment = x.s?.StatusEquipment,
                SourceData = x.s?.SourceData,
                ErrorMessage = x.s == null ? "Tidak ada di list" : ""
            }).ToList();

            return validatedSONumb;
        }
        public async Task<IEnumerable<vwBAPSReceive>> GetList(vmBAPSReceiveGrid filter)
        {
            var dataList = await serviceProvider.GetRequiredService<IvwBAPSReceiveService>().GetListAsync().ConfigureAwait(false);
            if (!string.IsNullOrEmpty(filter.mstCompanyInvoiceID))
            {
                dataList = dataList.Where(x => x.mstCompanyInvoiceID == filter.mstCompanyInvoiceID).ToList();
            }
            if (!string.IsNullOrEmpty(filter.mstCustomerInvoiceID))
            {
                dataList = dataList.Where(x => x.mstCustomerInvoiceID == filter.mstCustomerInvoiceID).ToList();
            }
            if (!string.IsNullOrEmpty(filter.StatusEquipment))
            {
                dataList = dataList.Where(x => x.StatusEquipment == filter.StatusEquipment).ToList();
            }
            if (!string.IsNullOrEmpty(filter.InvoiceType))
            {
                dataList = dataList.Where(x => x.InvoiceType == filter.InvoiceType).ToList();
            }
            if (!string.IsNullOrEmpty(filter.BapsType))
            {
                dataList = dataList.Where(x => x.BapsType == filter.BapsType).ToList();
            }
            if (!string.IsNullOrEmpty(filter.InvoiceTermType))
            {
                dataList = dataList.Where(x => x.InvoiceTermType == filter.InvoiceTermType).ToList();
            }
            if (!string.IsNullOrEmpty(filter.Product))
            {
                dataList = dataList.Where(x => x.Product == filter.Product).ToList();
            }
            if (!string.IsNullOrWhiteSpace(filter.StartDateInvoice))
            {
                if (DateTime.TryParseExact(filter.StartDateInvoice, "dd-MMM-yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime startDateInvoice))
                {
                    dataList = dataList.Where(x => x.StartDateInvoice.HasValue && x.StartDateInvoice.Value.Date >= startDateInvoice.Date).ToList();
                }
            }
            if (!string.IsNullOrWhiteSpace(filter.EndDateInvoice))
            {
                if (DateTime.TryParseExact(filter.EndDateInvoice, "dd-MMM-yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime endDateInvoice))
                {
                    dataList = dataList.Where(x => x.EndDateInvoice.HasValue && x.EndDateInvoice.Value.Date <= endDateInvoice.Date).ToList();
                }
            }
            if (!string.IsNullOrEmpty(filter.BAPSNumber))
            {
                dataList = dataList.Where(x => x.BAPSNumber != null && x.BAPSNumber.Contains(filter.BAPSNumber, StringComparison.OrdinalIgnoreCase)).ToList();
            }
            if (!string.IsNullOrWhiteSpace(filter.SubmitRTIStartDate) && !string.IsNullOrWhiteSpace(filter.SubmitRTIEndDate))
            {
                if (DateTime.TryParseExact(filter.SubmitRTIStartDate, "dd-MMM-yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime submitRTIStartDate)
                    && DateTime.TryParseExact(filter.SubmitRTIEndDate, "dd-MMM-yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime submitRTIEndDate))
                {
                    dataList = dataList.Where(x => x.SubmitRTIDate.HasValue &&
                    x.SubmitRTIDate.Value.Date >= submitRTIStartDate.Date &&
                    x.SubmitRTIDate.Value.Date <= submitRTIEndDate.Date).ToList();
                }
            }
            if (!string.IsNullOrEmpty(filter.PONumber))
            {
                dataList = dataList.Where(x => x.PONumber != null && x.PONumber.Contains(filter.PONumber, StringComparison.OrdinalIgnoreCase)).ToList();
            }
            if (!string.IsNullOrEmpty(filter.SiteID))
            {
                dataList = dataList.Where(x => x.SiteID != null && x.SiteID.Contains(filter.SiteID, StringComparison.OrdinalIgnoreCase)).ToList();
            }
            //if (filter.IsFOC.HasValue)
            //{
            //    dataList = dataList.Where(x => x.IsFOC == filter.IsFOC).ToList();
            //}
            return dataList;
        }

        public async Task<IEnumerable<vwBAPSReceiveSONumberReceived>> GetListDetail(vmBAPSReceiveGrid filter)
        {
            var dataList = await serviceProvider.GetRequiredService<IvwBAPSReceiveSONumberReceivedService>().GetListAsync().ConfigureAwait(false);
            if (!string.IsNullOrWhiteSpace(filter.ReceivedStartDate) && !string.IsNullOrWhiteSpace(filter.ReceivedEndDate))
            {
                if (DateTime.TryParseExact(filter.ReceivedStartDate, "dd-MMM-yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime receivedStartDate)
                    && DateTime.TryParseExact(filter.ReceivedEndDate, "dd-MMM-yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime receivedEndDate))
                {
                    dataList = dataList.Where(x => x.ReceivedDate.HasValue &&
                    x.ReceivedDate.Value.Date >= receivedStartDate.Date &&
                    x.ReceivedDate.Value.Date <= receivedEndDate.Date).ToList();
                }
            }
            return dataList;
        }
    }
}
