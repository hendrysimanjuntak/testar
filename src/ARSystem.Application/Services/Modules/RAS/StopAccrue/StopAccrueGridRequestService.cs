using ARSystem.Application.Interfaces;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.HTBGDBS03;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Application.Interfaces.Modules.RAS.StopAccrue;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Models;
using ARSystem.Infrastructure.Data;
using Microsoft.Extensions.DependencyInjection;
using System.Globalization;
using System.Linq.Expressions;

namespace ARSystem.Application.Services.Modules.RAS.StopAccrue
{
    public class StopAccrueGridRequestService(IUnitOfWorkFactory unitOfWorkFactory, IServiceProvider serviceProvider, IApplicationContext applicationContext) : IStopAccrueGridRequestService
    {
        private readonly CurrentUser _user = applicationContext.User;
        public async Task<IEnumerable<vwStopAccrue>> GetListByRoleAsync(int? StatusID, int? SubmissionTypeID, string? StartPeriod, string? EndPeriod)
        {
            if (_user.DepartmentCode == "DE000419")
            {
                var service = serviceProvider.GetRequiredService<IvwStopAccrueService>();
                Expression<Func<vwStopAccrue, bool>> customFilter = f => true;
                if (StatusID.HasValue)
                {
                    customFilter = service.CombineFiltersHelper(customFilter, f => f.StatusID == StatusID)!;
                }
                if (SubmissionTypeID.HasValue)
                {
                    customFilter = service.CombineFiltersHelper(customFilter, f => f.SubmissionTypeID == SubmissionTypeID)!;
                }
                if (!string.IsNullOrWhiteSpace(StartPeriod) && !string.IsNullOrWhiteSpace(EndPeriod))
                {
                    if (DateTime.TryParseExact(StartPeriod, "dd-MMM-yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime startPeriod)
                        && DateTime.TryParseExact(EndPeriod, "dd-MMM-yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime endPeriod))
                    {
                        customFilter = service.CombineFiltersHelper(customFilter,
                            f => f.CreatedDate.HasValue &&
                                 f.CreatedDate.Value.Date >= startPeriod.Date &&
                                 f.CreatedDate.Value.Date <= endPeriod.Date)!;
                    }
                }

                customFilter = service.CombineFiltersHelper(customFilter, f => f.StatusID == 16)!;
                var result = await service.GetListAsync(filter: customFilter).ConfigureAwait(false);

                return result.OrderByDescending(o => o.CreatedDate);
            }
            else
            {
                var service = serviceProvider.GetRequiredService<IvwStopAccrueService>();
                Expression<Func<vwStopAccrue, bool>> customFilter = f => true;
                if (StatusID.HasValue)
                {
                    customFilter = service.CombineFiltersHelper(customFilter, f => f.StatusID == StatusID)!;
                }
                if (SubmissionTypeID.HasValue)
                {
                    customFilter = service.CombineFiltersHelper(customFilter, f => f.SubmissionTypeID == SubmissionTypeID)!;
                }
                if (!string.IsNullOrWhiteSpace(StartPeriod) && !string.IsNullOrWhiteSpace(EndPeriod))
                {
                    if (DateTime.TryParseExact(StartPeriod, "dd-MMM-yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime startPeriod)
                        && DateTime.TryParseExact(EndPeriod, "dd-MMM-yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime endPeriod))
                    {
                        customFilter = service.CombineFiltersHelper(customFilter,
                            f => f.CreatedDate.HasValue &&
                                 f.CreatedDate.Value.Date >= startPeriod.Date &&
                                 f.CreatedDate.Value.Date <= endPeriod.Date)!;
                    }
                }

                customFilter = service.CombineFiltersHelper(customFilter, f => f.DepartementCode == _user.DepartmentCode || f.ActivityOwnerID == _user.UserId)!;
                var result = await service.GetListAsync(filter: customFilter).ConfigureAwait(false);
                var panellingData = result.Where(w => new List<int> { 12, 18 }.Contains(w.StatusID));
                if (panellingData.Any())
                {
                    var participant = await serviceProvider.GetRequiredService<ImstStopAccruePanellingParticipantService>()
                                                           .GetListAsync()
                                                           .ConfigureAwait(false);

                    var deptHeads = participant.Where(p => p.MstStopAccrueStatusID == 12).ToList();
                    var divHeads = participant.Where(p => p.MstStopAccrueStatusID == 19).ToList();

                    var empParticipant = await serviceProvider.GetRequiredService<IMF_EMPLOYEEService>()
                                                              .GetListAsync(filter: f => participant.Select(s => s.PositionCode).Contains(f.PositionCode) && f.Resign_status == "N")
                                                              .ConfigureAwait(false);

                    var participantApproval = await serviceProvider.GetRequiredService<IlogStopAccrueApprovalService>()
                                                              .GetListAsync(filter: f => panellingData.Select(s => s.ID).Contains(f.TrxStopAccrueID.Value))
                                                              .ConfigureAwait(false);

                    foreach (var item in panellingData)
                    {
                        var trxApprovals = participantApproval
                            .Where(a => a.TrxStopAccrueID == item.ID && a.Decision == "approve")
                            .ToList();

                        var approvedBy = trxApprovals.Select(a => a.CreatedBy).Distinct().ToList();

                        var approvedPositions = empParticipant
                            .Where(e => approvedBy.Contains(e.Employ_Id_TBGSYS))
                            .Select(e => e.PositionCode)
                            .Distinct()
                            .ToList();

                        var duplicateGroups = participant
                            .GroupBy(p => new { p.PositionCode, p.PanellingGroup })
                            .Where(g => g.Count() > 1)
                            .ToList();

                        var notFullyApprovedNames = new List<string>();

                        foreach (var group in duplicateGroups)
                        {
                            var groupParticipants = group.ToList();

                            var groupPositionCodes = groupParticipants.Select(p => p.PositionCode).Distinct().ToList();

                            var approvalsForGroup = empParticipant
                                .Where(e => groupPositionCodes.Contains(e.PositionCode) && approvedBy.Contains(e.Employ_Id_TBGSYS))
                                .ToList();

                            if (approvalsForGroup.Count < 2)
                            {
                                var empNames = empParticipant
                                    .Where(e => groupPositionCodes.Contains(e.PositionCode))
                                    .Select(e => e.name)
                                    .ToList();

                                notFullyApprovedNames.AddRange(empNames);
                            }
                        }


                        var approvedEmp = empParticipant.Where(e => approvedBy.Contains(e.Employ_Id_TBGSYS)).ToList();

                        var approvedDeptHeads = deptHeads
                            .Where(p => approvedEmp.Any(e => e.PositionCode == p.PositionCode))
                            .ToList();

                        var pendingDeptHeads = deptHeads
                            .Where(p => !approvedDeptHeads.Any(a => a.PositionCode == p.PositionCode))
                            .ToList();

                        var pendingDeptHeadNames = empParticipant
                            .Where(e => pendingDeptHeads.Select(p => p.PositionCode).Contains(e.PositionCode) &&
                                        !approvedBy.Contains(e.Employ_Id_TBGSYS))
                            .Select(e => e.name)
                            .ToList();

                        var relatedDivHeads = divHeads
                            .Where(dv => approvedDeptHeads.Select(dh => dh.PanellingGroup).Contains(dv.PanellingGroup))
                            .ToList();

                        var pendingDivHeadNames = empParticipant
                            .Where(e => relatedDivHeads.Select(p => p.PositionCode).Contains(e.PositionCode) &&
                                        !approvedBy.Contains(e.Employ_Id_TBGSYS))
                            .Select(e => e.name)
                            .ToList();

                        var activityOwnerNames = pendingDeptHeadNames
                            .Concat(pendingDivHeadNames)
                            .Concat(notFullyApprovedNames)
                            .Distinct()
                            .ToList();

                        item.ActivityOwner = string.Join(", ", activityOwnerNames);
                    }
                }
                return result.OrderByDescending(o => o.CreatedDate);
            }
        }
        public async Task<IEnumerable<vwStopAccrue>> GetListApprovalByRoleAsync(int? StatusID, int? SubmissionTypeID)
        {
            var service = serviceProvider.GetRequiredService<IvwStopAccrueService>();

            Expression<Func<vwStopAccrue, bool>> customFilter = f => true;
            if (StatusID.HasValue)
            {
                customFilter = service.CombineFiltersHelper(customFilter, f => f.StatusID == StatusID)!;
            }
            if (SubmissionTypeID.HasValue)
            {
                customFilter = service.CombineFiltersHelper(customFilter, f => f.SubmissionTypeID == SubmissionTypeID)!;
            }

            customFilter = service.CombineFiltersHelper(customFilter, f => f.ActivityOwnerID == _user.UserId || new List<int> { 12, 18 }.Contains(f.StatusID));

            var result = await service.GetListAsync(filter: customFilter).ConfigureAwait(false);
            var temp = result;

            var picData = result.Where(w => new List<int> { 8, 10, 17 }.Contains(w.StatusID));
            if (picData.Any())
            {
                var criteriaData = await serviceProvider.GetRequiredService<ItrxStopAccrueCriteriaService>()
                                                        .GetListAsync(filter: f => picData.Select(s => s.ID).Contains(f.TrxStopAccrueID))
                                                        .ConfigureAwait(false);

                var detailCaseData = await serviceProvider.GetRequiredService<ImstStopAccrueDetailCaseService>()
                                                          .GetListAsync(filter: f => criteriaData.Select(s => s.MstStopAccrueDetailCaseID).Contains(f.ID))
                                                          .ConfigureAwait(false);

                var picSuperior = await serviceProvider.GetRequiredService<IMF_EMPLOYEEService>()
                                                       .GetListAsync(filter: f => detailCaseData.Select(s => s.PICPositionCode).Contains(f.PositionCode) && f.Resign_status == "N")
                                                       .ConfigureAwait(false);
            }

            var panellingData = result.Where(w => new List<int> { 12, 18 }.Contains(w.StatusID));
            if (panellingData.Any())
            {
                var participant = await serviceProvider.GetRequiredService<ImstStopAccruePanellingParticipantService>()
                                                       .GetListAsync(filter: f => f.PositionCode == _user.PositionCode && f.IsActive == true)
                                                       .ConfigureAwait(false);

                if (participant.Any())
                {
                    var empUser = await serviceProvider.GetRequiredService<IMF_EMPLOYEEService>()
                                                       .GetListAsync(filter: f => f.Employ_Id_TBGSYS == _user.UserId)
                                                       .ConfigureAwait(false);

                    char? currentUserLevel = empUser.FirstOrDefault()?.LevelPositionID?.Trim().LastOrDefault();
                    var currentUserPanellingGroups = participant.Select(s => s.PanellingGroup).ToList();

                    var allParticipantsInGroup = await serviceProvider.GetRequiredService<ImstStopAccruePanellingParticipantService>()
                                                                      .GetListAsync(filter: f => currentUserPanellingGroups.Contains(f.PanellingGroup) && f.IsActive == true)
                                                                      .ConfigureAwait(false);

                    var participantsByGroup = allParticipantsInGroup.GroupBy(g => g.PanellingGroup)
                                                                     .ToDictionary(
                                                                         k => k.Key,
                                                                         v => v.GroupBy(x => x.LevelPositionID)
                                                                               .ToDictionary(k => k.Key, x => x.Count())
                                                                     );

                    var requiredApprovalsByGroup = new Dictionary<int, int>();

                    foreach (var panellingGroup in currentUserPanellingGroups)
                    {
                        if (participantsByGroup.ContainsKey(panellingGroup))
                        {
                            var levelCounts = participantsByGroup[panellingGroup];
                            var currentUserCountInGroup = allParticipantsInGroup
                                .Count(p => p.PanellingGroup == panellingGroup
                                         && p.LevelPositionID == currentUserLevel
                                         && p.PositionCode == _user.PositionCode);

                            requiredApprovalsByGroup[(int)panellingGroup] = currentUserCountInGroup;
                            if (currentUserLevel == '4')
                            {
                                var participantsInThisGroup = allParticipantsInGroup.Where(p => p.PanellingGroup == panellingGroup).ToList();

                                var deptHeadCount = participantsInThisGroup.Count(p => p.LevelPositionID == '5');

                                var allHistoricalParticipants = await serviceProvider.GetRequiredService<ImstStopAccruePanellingParticipantService>()
                                                                                     .GetListAsync(filter: f => f.PanellingGroup == panellingGroup)
                                                                                     .ConfigureAwait(false);

                                var hadDeptHead = allHistoricalParticipants.Any(p => p.LevelPositionID == '5');

                                if (hadDeptHead && deptHeadCount == 0)
                                {
                                    var replacedDeptHeadCount = allHistoricalParticipants
                                        .Where(p => p.LevelPositionID == '5')
                                        .Select(p => p.PositionCode)
                                        .Distinct().ToList()
                                        .Count(code => participantsInThisGroup.Any(ap => ap.PositionCode == code && ap.LevelPositionID == '4'));

                                    requiredApprovalsByGroup[(int)panellingGroup] += replacedDeptHeadCount;
                                }
                            }
                        }
                    }

                    var participantApprove = await serviceProvider.GetRequiredService<IlogStopAccrueApprovalService>()
                                                                  .GetListAsync(filter: f => f.CreatedBy == _user.UserId && f.Decision == "approve")
                                                                  .ConfigureAwait(false);

                    var approvalCountByTrx = participantApprove.GroupBy(g => g.TrxStopAccrueID).ToDictionary(k => k.Key, v => v.Count());

                    var allEmployees = await serviceProvider.GetRequiredService<IMF_EMPLOYEEService>()
                                                            .GetListAsync(filter: f => f.Resign_status == "N")
                                                            .ConfigureAwait(false);

                    var filteredResult = new List<vwStopAccrue>();

                    foreach (var item in panellingData)
                    {
                        var trxPanellingGroup = currentUserPanellingGroups.FirstOrDefault();

                        var requiredApprovals = requiredApprovalsByGroup.ContainsKey((int)trxPanellingGroup)
                                                ? requiredApprovalsByGroup[(int)trxPanellingGroup]
                                                : 1;

                        var currentApprovals = approvalCountByTrx.ContainsKey(item.ID)
                                               ? approvalCountByTrx[item.ID]
                                               : 0;

                        bool previousLevelApproved = true;

                        if (currentUserLevel == '4')
                        {
                            var deptHeadInGroup = allParticipantsInGroup
                                .Where(p => p.PanellingGroup == trxPanellingGroup && p.LevelPositionID == '5')
                                .ToList();
                            if (deptHeadInGroup.Any())
                            {
                                var deptHeadPositionCodes = deptHeadInGroup.Select(s => s.PositionCode).ToList();
                                var deptHeadEmployees = allEmployees.Where(e => deptHeadPositionCodes.Contains(e.PositionCode)).Select(e => e.Employ_Id_TBGSYS).ToList();
                                var deptHeadApprovals = await serviceProvider.GetRequiredService<IlogStopAccrueApprovalService>()
                                                                             .GetListAsync(filter: f => deptHeadEmployees.Contains(f.CreatedBy)
                                                                                                    && f.TrxStopAccrueID == item.ID
                                                                                                    && f.Decision == "approve")
                                                                             .ConfigureAwait(false);

                                previousLevelApproved = deptHeadApprovals.Any();
                            }
                        }
                        if (currentApprovals < requiredApprovals && previousLevelApproved)
                        {
                            item.ActivityOwner = _user.UserName;
                            filteredResult.Add(item);
                        }
                    }
                    result = filteredResult;
                }
                else
                {
                    result = result.Where(w => !new List<int> { 12, 18 }.Contains(w.StatusID)).Distinct();
                }
            }

            return result.OrderByDescending(o => o.CreatedDate);
        }
    }
}
