using ARSystem.Application.DTOs.RAS.StopAccrue;
using ARSystem.Application.Interfaces;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.HTBGDBS03;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBiGSys;
using ARSystem.Application.Interfaces.Modules.RAS.StopAccrue;
using ARSystem.Infrastructure.Data;
using Microsoft.Extensions.DependencyInjection;

namespace ARSystem.Application.Services.Modules.RAS.StopAccrue
{
    public class StopAccrueSONumberDetailService(IUnitOfWorkFactory unitOfWorkFactory, IServiceProvider serviceProvider, IApplicationContext applicationContext) : IStopAccrueSONumberDetailService
    {
        public async Task<IEnumerable<StopAccrueSONumberDetailDTO>> GetList(int trxStopAccrueID)
        {
            var headerData = await serviceProvider.GetRequiredService<ItrxStopAccrueService>().GetListAsync(filter: f => f.ID == trxStopAccrueID).ConfigureAwait(false);
            var submissionType = await serviceProvider.GetRequiredService<ImstStopAccrueSubmissionTypeService>().GetListAsync(filter: f => headerData.Select(h => h.SubmissionTypeID).Contains(f.ID)).ConfigureAwait(false);
            var criteriaData = await serviceProvider.GetRequiredService<ItrxStopAccrueCriteriaService>().GetListAsync(filter: f => headerData.Select(h => h.ID).Contains(f.TrxStopAccrueID) && f.IsActive == true).ConfigureAwait(false);
            var soNumbData = await serviceProvider.GetRequiredService<ItrxStopAccrueCriteriaSONumberService>().GetListAsync(filter: f => criteriaData.Select(c => c.ID).Contains(f.TrxStopAccrueCriteriaID) && f.IsActive == true).ConfigureAwait(false);
            var detailCase = await serviceProvider.GetRequiredService<ImstStopAccrueDetailCaseService>().GetListAsync(filter: f => criteriaData.Select(x => x.MstStopAccrueDetailCaseID).Contains(f.ID)).ConfigureAwait(false);
            var categoryCase = await serviceProvider.GetRequiredService<ImstStopAccrueCategoryCaseService>().GetListAsync().ConfigureAwait(false);
            var division = await serviceProvider.GetRequiredService<ImstDivisionService>().GetListAsync(filter: f => detailCase.Select(s => s.PICDivision).Contains(f.DivisionCode)).ConfigureAwait(false);
            var categoryAttachment = await serviceProvider.GetRequiredService<ItrxARDocumentService>().GetListAsync(filter: f => criteriaData.Select(s => s.ID.ToString()).Contains(f.trxID) && f.Modul == "Stop Accrue").ConfigureAwait(false);
            var empDivision = await serviceProvider.GetRequiredService<IMF_EMPLOYEEService>().GetListAsync(filter: f => detailCase.Select(s => s.PICPositionCode).Contains(f.PositionCode) && f.Resign_status == "N").ConfigureAwait(false);
            var empDivSuperior = await serviceProvider.GetRequiredService<IMF_EMPLOYEEService>().GetListAsync(filter: f => empDivision.Select(s => s.Report_Code).Contains(f.Employ_Id_TBGSYS)).ConfigureAwait(false);
            var headerOwner = await serviceProvider.GetRequiredService<IMF_EMPLOYEEService>().GetListAsync(filter: f => headerData.Select(s => s.ActivityOwner).Contains(f.Employ_Id_TBGSYS)).ConfigureAwait(false);
            var headerOwnerName = headerOwner.Count() > 0 ? headerOwner.FirstOrDefault().name : "";
            var masterList = await serviceProvider.GetRequiredService<IvwStopAccrueSiteService>().GetListAsync(filter: f => soNumbData.Select(s => s.SONumber).Contains(f.SoNumber)).ConfigureAwait(false);
            var order = await serviceProvider.GetRequiredService<ImstOrderService>().GetListAsync(filter: f => masterList.Select(s => s.SoNumber).Contains(f.SONumber)).ConfigureAwait(false);
            var product = await serviceProvider.GetRequiredService<ImstProductService>().GetListAsync(filter: f => order.Select(s => s.ProductID).Contains(f.ProductID)).ConfigureAwait(false);
            var remaining = await serviceProvider.GetRequiredService<IvwStopAccrueService>().GetListAsync(filter: f => f.ID == trxStopAccrueID).ConfigureAwait(false);

            var result =
                from h in headerData
                join r in remaining on h.ID equals r.ID
                join st in submissionType on h.SubmissionTypeID equals st.ID into stJoin
                from st in stJoin.DefaultIfEmpty()

                join c in criteriaData on h.ID equals c.TrxStopAccrueID

                let criteriaID = c?.ID ?? 0
                let categoryCaseID = c?.MstStopAccrueCategoryCaseID ?? 0
                let detailCaseID = c?.MstStopAccrueDetailCaseID ?? 0
                let trxID = c?.ID.ToString() ?? ""

                join catt in categoryAttachment on trxID equals catt.trxID into cattJoin
                from catt in cattJoin.DefaultIfEmpty()

                join ca in categoryCase on categoryCaseID equals ca.ID into caJoin
                from ca in caJoin.DefaultIfEmpty()

                join d in detailCase on detailCaseID equals d.ID into dJoin
                from d in dJoin.DefaultIfEmpty()

                let picDivisionCode = d?.PICDivision ?? ""
                let picPositionCode = d?.PICPositionCode ?? ""

                join ed in empDivision on picPositionCode equals ed.PositionCode into edJoin
                from ed in edJoin.DefaultIfEmpty()

                let reportCode = ed?.Report_Code ?? ""

                join eds in empDivSuperior on reportCode equals eds.Employ_Id_TBGSYS into edsJoin
                from eds in edsJoin.DefaultIfEmpty()

                join di in division on picDivisionCode equals di.DivisionCode into diJoin
                from di in diJoin.DefaultIfEmpty()

                join so in soNumbData on criteriaID equals so.TrxStopAccrueCriteriaID into soJoin
                from so in soJoin.DefaultIfEmpty()

                let soNumber = so?.SONumber ?? ""

                join m in masterList on soNumber equals m.SoNumber into mJoin
                from m in mJoin.DefaultIfEmpty()

                join o in order on soNumber equals o.SONumber into oJoin
                from o in oJoin.DefaultIfEmpty()

                join p in product on (o?.ProductID ?? 0) equals p.ProductID into pJoin
                from p in pJoin.DefaultIfEmpty()

                select new StopAccrueSONumberDetailDTO
                {
                    TrxStopAccrueID = h.ID,
                    RequestorID = h.CreatedBy,
                    RequestNumber = h.RequestNumber,
                    StatusID = h.StatusID,
                    SONumber = so?.SONumber,
                    SubmissionTypeID = h.SubmissionTypeID ?? 0,
                    SubmissionType = st?.SubmissionType,
                    RequestRemarks = h.RequestRemarks,
                    SiteID = m?.SiteID,
                    SiteName = m?.SiteName,
                    Company = m?.CompanyID,
                    Customer = m?.CustomerID,
                    Product = p?.Product,
                    RFIDate = m?.RFIDone,
                    EndBapsDate = m?.EndBapsDate,
                    TrxStopAccrueCriteriaID = c.ID,
                    CategoryCaseID = ca?.ID,
                    CategoryCase = ca?.Category,
                    CaseRemarks = c?.Remarks,
                    RiskMitigation = c?.RiskMitigation,
                    ActivityPlan = c?.ActivityPlan,
                    DetailCaseID = d?.ID,
                    DetailCase = d?.DetailName,
                    PICDivision = ed?.name,
                    Division = di?.DivisionName,
                    SACEffectiveDate = c?.EffectiveDate,
                    ADJStartEffectiveDate = c?.StartEffectiveDate,
                    ADJEndEffectiveDate = c?.EndEffectiveDate,
                    HACStartEffectiveDate = h.StartEffectiveDate,
                    HACEndEffectiveDate = h.EndEffectiveDate,
                    DismantleDate = so?.DismantleDate,
                    CriteriaRemarks = c?.Remarks,
                    RevenueAmount = so?.RevenueAmount,
                    AdjustmentRevenue = so?.AdjustmentRevenue,
                    CapexAmount = so?.CapexAmount,
                    CompensationAmount = so?.CompensationAmount,
                    ActivityOwnerID = (h.StatusID == 8 || h.StatusID == 17) ? ed?.Employ_Id_TBGSYS :
                                      (h.StatusID == 10) ? eds?.Employ_Id_TBGSYS : h.ActivityOwner,
                    ActivityOwnerName = (h.StatusID == 8 || h.StatusID == 17) ? ed?.name :
                                        (h.StatusID == 10) ? eds?.name :
                                        (h.StatusID == 12) ? "Panelling Participant" : headerOwnerName,
                    FilePath = catt?.FilePath ?? "",
                    RemainingLT = r.RemainingLT,
                    RemainingApproval = r.RemainingApproval,
                    TenantTypeCategory = h.TenantTypeCategory,
                    IsChange = c?.IsChange
                };

            return result;

        }
    }
}
