using System.Globalization;
using System.Linq.Expressions;
using ARSystem.Application.Interfaces;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Application.Interfaces.Modules.RAS.ApprovalException;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Models;
using ARSystem.Infrastructure.Data;
using Microsoft.Extensions.DependencyInjection;

namespace ARSystem.Application.Services.Modules.RAS.ApprovalException
{
    public class ApprovalExceptionGridService(IUnitOfWorkFactory unitOfWorkFactory, IServiceProvider serviceProvider, IApplicationContext applicationContext) : IApprovalExceptionGridService
    {
        private readonly CurrentUser _user = applicationContext.User;
        public async Task<IEnumerable<vwApprovalException>> GetList(string? Status, string? StartPeriod, string? EndPeriod)
        {
            var grid = serviceProvider.GetRequiredService<IvwApprovalExceptionService>();
            Expression<Func<vwApprovalException, bool>> customFilter = f => true;
            if (!string.IsNullOrWhiteSpace(Status))
            {
                customFilter = grid.CombineFiltersHelper(customFilter, f => f.Status == Status)!;
            }
            if (!string.IsNullOrWhiteSpace(StartPeriod) && !string.IsNullOrWhiteSpace(EndPeriod))
            {
                if (DateTime.TryParseExact(StartPeriod, "dd-MMM-yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime startPeriod)
                    && DateTime.TryParseExact(EndPeriod, "dd-MMM-yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime endPeriod))
                {
                    customFilter = grid.CombineFiltersHelper(customFilter,
                        f => f.RequestDate.Date >= startPeriod.Date &&
                             f.RequestDate.Date <= endPeriod.Date)!;
                }
            }
            customFilter = grid.CombineFiltersHelper(customFilter, f => ("," + f.PIC_ID.Replace(" ", "") + ",").Contains("," + _user.UserId + ","));

            var result = await grid.GetListAsync(filter: customFilter).ConfigureAwait(false);
            return result.OrderByDescending(o => o.ID);
        }
    }
}
