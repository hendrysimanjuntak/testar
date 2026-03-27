using ARSystem.Application.Interfaces.Modules.RAS.StopAccrue;
using ARSystem.Application.Interfaces;
using ARSystem.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ARSystem.Application.DTOs.RAS.StopAccrue;
using ARSystem.Application.Interfaces.Entities;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using Dapper;
using Microsoft.Extensions.DependencyInjection;
using ARSystem.Domain.Models;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.HTBGDBS03;

namespace ARSystem.Application.Services.Modules.RAS.StopAccrue
{
    public class StopAccrueDashboardAmountService(IUnitOfWorkFactory unitOfWorkFactory, IServiceProvider serviceProvider, IApplicationContext applicationContext) : IStopAccrueDashboardAmountService
    {
        private readonly CurrentUser _user = applicationContext.User;
        public async Task<IEnumerable<StopAccrueDashboardAmountDto>> GetByUserDirectorate()
        {
            var currentYear = DateTime.Now.Year;

            // Ambil data threshold yang aktif dan sesuai direktorat
            var masterThresholdService = serviceProvider.GetRequiredService<ImstStopAccrueThresholdService>();
            var masterThreshold = await masterThresholdService
                .GetListAsync(f => f.Directorate == _user.DirectorateCode)
                .ConfigureAwait(false);

            var availableYears = masterThreshold
               .Where(x => x.IsActive == true && x.PeriodYear.HasValue && x.PeriodYear <= currentYear)
               .Select(x => x.PeriodYear)
               .Distinct()
               .OrderByDescending(y => y);

            var targetYear = availableYears.FirstOrDefault();

            var selectedThresholds = masterThreshold
                .Where(x => x.IsActive == true && x.PeriodYear.HasValue && x.PeriodYear == targetYear)
                .ToList();

            var totalThreshold = selectedThresholds.Sum(x => x.Amount);

            // Ambil data header
            var headerService = serviceProvider.GetRequiredService<ItrxStopAccrueService>();
            var headerData = await headerService
                .GetListAsync(f => masterThreshold.Select(m => m.Directorate).Contains(f.DirectorateCode))
                .ConfigureAwait(false);

            // Mapping header berdasarkan ID
            var headerDict = headerData.ToDictionary(h => h.ID);

            // Ambil data kriteria
            var criteriaService = serviceProvider.GetRequiredService<ItrxStopAccrueCriteriaService>();
            var criteriaData = await criteriaService
                .GetListAsync(f => headerDict.Keys.Contains(f.TrxStopAccrueID))
                .ConfigureAwait(false);

            // Mapping criteria berdasarkan ID dan GroupBy StopAccrueID
            var criteriaDict = criteriaData.GroupBy(c => c.TrxStopAccrueID)
                                           .ToDictionary(g => g.Key, g => g.ToList());

            // Ambil data SO Number
            var soNumberService = serviceProvider.GetRequiredService<ItrxStopAccrueCriteriaSONumberService>();
            var sonumberData = await soNumberService
                .GetListAsync(f => criteriaData.Select(c => c.ID).Contains(f.TrxStopAccrueCriteriaID))
                .ConfigureAwait(false);

            // Mapping SONumber berdasarkan CriteriaID
            var soNumberDict = sonumberData.GroupBy(s => s.TrxStopAccrueCriteriaID)
                                           .ToDictionary(g => g.Key, g => g.ToList());

            // Proses pembuatan result
            var result = masterThreshold.Select(mt =>
            {
                // Ambil semua header sesuai direktorat
                var headers = headerData.Where(h => h.DirectorateCode == mt.Directorate);

                decimal fpOnProcess = 0;
                decimal fpOnFinished = 0;

                foreach (var header in headers)
                {
                    if (!criteriaDict.TryGetValue(header.ID, out var criteriaList))
                        continue;

                    foreach (var criteria in criteriaList)
                    {
                        if (!soNumberDict.TryGetValue(criteria.ID, out var soList))
                            continue;

                        foreach (var so in soList)
                        {
                            if (header.StatusID == 16)
                                fpOnFinished += so.RevenueAmount ?? 0;
                            else if(header.StatusID != 5 && header.StatusID != 16)
                                fpOnProcess += so.RevenueAmount ?? 0;
                        }
                    }
                }

                var threshold = mt.Amount;

                return new StopAccrueDashboardAmountDto
                {
                    Directorate = mt.Directorate,
                    Threshold = totalThreshold,
                    FPOnProcess = fpOnProcess,
                    FPOnFinished = fpOnFinished,
                    Remaining = threshold - (fpOnProcess + fpOnFinished)
                };
            }).ToList();

            return result;
        }

        public async Task<IEnumerable<StopAccrueDashboardAmountDto>> GetByRequestorDirectorate(string userID)
        {
            var requestorData = await serviceProvider.GetRequiredService<IMF_EMPLOYEEService>()
                                                       .GetListAsync(filter: f => f.Employ_Id_TBGSYS == userID && f.Resign_status == "N")
                                                       .ConfigureAwait(false);
            var requestorEmp = requestorData.FirstOrDefault();
            var masterThreshold = await serviceProvider.GetRequiredService<ImstStopAccrueThresholdService>()
													   .GetListAsync(filter: f => f.Directorate == requestorEmp.DirectorateCode && f.IsActive == true)
													   .ConfigureAwait(false);
			var headerData = await serviceProvider.GetRequiredService<ItrxStopAccrueService>()
												  .GetListAsync(filter: f => masterThreshold.Select(s => s.Directorate).Contains(f.DirectorateCode))
												  .ConfigureAwait(false);
			var criteriaData = await serviceProvider.GetRequiredService<ItrxStopAccrueCriteriaService>()
												  .GetListAsync(filter: f => headerData.Select(s => s.ID).Contains(f.TrxStopAccrueID))
												  .ConfigureAwait(false);
			var sonumberData = await serviceProvider.GetRequiredService<ItrxStopAccrueCriteriaSONumberService>()
												  .GetListAsync(filter: f => criteriaData.Select(s => s.ID).Contains(f.TrxStopAccrueCriteriaID))
												  .ConfigureAwait(false);
			var result = from m in masterThreshold
						 join h in headerData on m.Directorate equals h.DirectorateCode
						 join c in criteriaData on h.ID equals c.TrxStopAccrueID
						 join s in sonumberData on c.ID equals s.TrxStopAccrueCriteriaID 
						 group new { m, h, c, s } by m.Directorate into g
						 let threshold = g.Sum(x => x.m?.Amount ?? 0)
						 let fpOnProcess = g.Sum(x => x.h?.StatusID != 16 ? x.s?.RevenueAmount ?? 0 : 0)
						 let fpOnFinished = g.Sum(x => x.h?.StatusID == 16 ? x.s?.RevenueAmount ?? 0 : 0)
						 select new StopAccrueDashboardAmountDto
						 {
							 Directorate = g.Key,
							 Threshold = threshold,
							 FPOnProcess = fpOnProcess,
							 FPOnFinished = fpOnFinished,
							 Remaining = threshold - (fpOnProcess + fpOnFinished)
						 };
			return result;
		}


	}
}
