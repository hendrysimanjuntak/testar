using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Models.ViewModels.PenaltyKeterlambatan;
using ARSystem.Infrastructure.Data;
using Castle.Core.Resource;
using ClosedXML.Excel;
using Microsoft.Extensions.DependencyInjection;

namespace ARSystem.Application.Services.Modules.FIN.PenaltyKeterlambatan
{
    public class HoldUnholdValidateSONumberService(IUnitOfWorkFactory unitOfWorkFactory, IServiceProvider serviceProvider) : IHoldUnholdValidateSONumberService
    {
        //public async Task<List<vmHoldUnholdPreview>> ValidateAmount(IEnumerable<IXLRangeRow> rows)
        //{
        //    // Ambil SONumber dari file Excel
        //    var previewResult = rows
        //        .Select(row => new vmHoldUnholdPreview
        //        {
        //            InvNo = row.Cell(1).GetString()?.Trim(),
        //            InvPenalty = row.Cell(2).GetString()?.Trim() // ← ambil kolom ke-2
        //        })
        //        .Where(p => !string.IsNullOrEmpty(p.InvNo)) // abaikan baris kosong
        //        .ToList();

        //    if (!previewResult.Any())
        //        return new List<vmHoldUnholdPreview>
        //        {
        //            new vmHoldUnholdPreview { ErrorMessage = "No InvNo found in file." }
        //        };

        //    // Ambil SONumber yang ada di database (MasterList) trxFinArrPenalty
        //    var GettrxFinArrPenalty = await serviceProvider.GetRequiredService<ItrxFinArrPenaltyService>().GetListAsync(filter: f => previewResult.Select(s => s.InvNo).Contains(f.InvNo)).ConfigureAwait(false);
        //    var GetInvPayment = await serviceProvider.GetRequiredService<ItrxFinArrPenaltyService>().GetListAsync(filter: f => previewResult.Select(s => s.InvNo).Contains(f.InvNo)).ConfigureAwait(false);

        //    // Validasi InvNo berdasarkan data di trxFinArrHoldUnhold
        //    var validatedInvNo = (from p in previewResult
        //                          join t in GettrxFinArrPenalty on p.InvNo equals t.InvNo into tempInv
        //                          from t in tempInv.DefaultIfEmpty()
        //                          select new vmHoldUnholdPreview
        //                          {
        //                              InvNo = p.InvNo,
        //                              //InvPenalty = t?.InvPenalty,
        //                              ReceiptDate = t?.ReceiptDate,
        //                              PenaltyAmount = t?.PenaltyAmount ?? 0,
        //                              CompanyID = t?.CompanyID,
        //                              CustomerID = t?.CustomerID,
        //                              ErrorMessage = t == null ? "InvNo is not exist in trxFinArrPenalty" : ""
        //                          }).ToList();

        //    return validatedInvNo;

        //}

        public async Task<List<vmHoldUnholdPreview>> ValidateAmount(IEnumerable<IXLRangeRow> rows)
        {
            // Ambil InvNo dan InvPenalty dari file Excel
            var previewResult = rows
                .Select(row => new vmHoldUnholdPreview
                {
                    InvNo = row.Cell(1).GetString()?.Trim(),
                    InvPenalty = row.Cell(2).GetString()?.Trim() // Ambil InvPenalty
                })
                .Where(p => !string.IsNullOrEmpty(p.InvNo) && !string.IsNullOrEmpty(p.InvPenalty)) // Pastikan tidak kosong
                .ToList();

            if (!previewResult.Any())
                return new List<vmHoldUnholdPreview>
        {
            new vmHoldUnholdPreview { ErrorMessage = "No InvNo or InvPenalty found in file." }
        };

            // Ambil semua data trxFinArrPenalty yang memiliki InvNo sesuai dari file
            var GettrxFinArrPenalty = await serviceProvider
                .GetRequiredService<ItrxFinArrPenaltyService>()
                .GetListAsync(filter: f => previewResult
                    .Select(s => s.InvNo)
                    .Concat(previewResult.Select(s => s.InvPenalty))
                    .Contains(f.InvNo)) // Ambil semua InvNo & InvPenalty yang mungkin ada di DB
                .ConfigureAwait(false);

            // Validasi InvNo dan InvPenalty
            var validatedResult = previewResult.Select(p =>
            {
                var dbInv = GettrxFinArrPenalty.FirstOrDefault(x => x.InvNo == p.InvNo);
                var dbPenalty = GettrxFinArrPenalty.FirstOrDefault(x => x.InvNo == p.InvPenalty);

                var result = new vmHoldUnholdPreview
                {
                    InvNo = p.InvNo,
                    InvPenalty = p.InvPenalty
                };

                // Cek apakah InvNo ada di DB
                if (dbInv == null)
                {
                    result.ErrorMessage = "Invoice Number is not exist.";
                    return result;
                }

                // Cek apakah InvPenalty ada di DB
                if (dbPenalty == null)
                {
                    result.ErrorMessage = "Invoice Penalty is not exist.";
                    return result;
                }

                if (dbInv.ReceiptDate == null)
                {
                    result.ErrorMessage = "ReceiptDate is null.";
                    return result;
                }

                // Jika keduanya ada → valid
                result.ReceiptDate = dbInv.ReceiptDate;
                result.PenaltyAmount = dbInv.PenaltyAmount;
                result.CompanyID = dbInv.CompanyID;
                result.CustomerID = dbInv.CustomerID;
                result.ErrorMessage = ""; // valid

                result.CompanyID = dbInv.CompanyID;
                result.CustomerID = dbInv.CustomerID;
                result.DPPAmount = dbInv.DPP;
                result.PercentagePenaltyToDPP = dbInv.PercentagePenaltyToDPP;

                return result;
            }).ToList();

            return validatedResult;
        }


    }
}
