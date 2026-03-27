using ARSystem.Application.Interfaces;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Enums;
using ARSystem.Domain.Models;
using ARSystem.Infrastructure.Data;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Threading.Tasks;

namespace ARSystem.Application.Services
{
    public class BackgroundProcessLogger : IBackgroundProcessLogger
    {
        private readonly IUnitOfWorkFactory _unitOfWorkFactory;
        private readonly IServiceScopeFactory _scopeFactory;

        public BackgroundProcessLogger(
            IUnitOfWorkFactory unitOfWorkFactory,
            IServiceScopeFactory scopeFactory)
        {
            _unitOfWorkFactory = unitOfWorkFactory;
            _scopeFactory = scopeFactory;
        }

        public async Task<long> StartAsync(
            string jobName,
            string referenceId,
            BackgroundRunContext context)
        {
            try
            {
                using var scope = _scopeFactory.CreateScope();

                var appContext =
                    scope.ServiceProvider.GetRequiredService<IApplicationContext>();

                var logService =
                    scope.ServiceProvider.GetRequiredService<IlogARBackgroudProcessService>();

                var user = context?.User as CurrentUser;

                appContext.SetRunContext(
                    user,
                    context?.CompanyGroupID,
                    context?.CompanyID,
                    context?.CompanyGroupName);

                using var uowAR =
                    _unitOfWorkFactory.Create(ConnectionStringKey.TBIGSYSDB01_TBGARSystem);

                var entity = new logARBackgroudProcess
                {
                    JobName = jobName,
                    ReferenceID = referenceId,
                    Status = "RUNNING",
                    Progress = 0,
                    CreatedBy = user?.UserId,
                    CreatedDate = DateTime.UtcNow,
                    StartedDate = DateTime.UtcNow
                };

                await logService.AddAsync(uowAR, entity);
                await uowAR.SaveChangesAsync();

                return entity.ID;
            }
            catch (Exception ex)
            {
                // ❗ JANGAN THROW
                Console.WriteLine($"[StartAsync FAILED] {ex}");

                // return dummy jobId supaya job tetap jalan
                return 0;
            }
        }


        public async Task UpdateProgressAsync(
             long jobId,
             int progress,
             string message, BackgroundRunContext context)
        {
            if (jobId <= 0) return;

            try
            {
                using var scope = _scopeFactory.CreateScope();

                var appContext =
                    scope.ServiceProvider.GetRequiredService<IApplicationContext>();

                var logService =
                    scope.ServiceProvider.GetRequiredService<IlogARBackgroudProcessService>();

                var user = context?.User as CurrentUser;

                appContext.SetRunContext(
                    user,
                    context?.CompanyGroupID,
                    context?.CompanyID,
                    context?.CompanyGroupName);

                using var uowAR =
                    _unitOfWorkFactory.Create(ConnectionStringKey.TBIGSYSDB01_TBGARSystem);

                var entity = await logService.GetByPKAsync(uowAR, jobId);
                if (entity == null) return;

                entity.Progress = Math.Clamp(progress, 0, 100);
                entity.Message = message?.Length > 4000
                    ? message.Substring(0, 4000)
                    : message;

                await logService.UpdateAsync(uowAR, entity);
                await uowAR.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                // ❗ swallow
                Console.WriteLine($"[UpdateProgressAsync FAILED] JobId={jobId} {ex}");
            }
        }


        public async Task CompleteAsync(long jobId, BackgroundRunContext context, string message = null)
        {
            try
            {
                using var scope = _scopeFactory.CreateScope();

                var appContext =
                    scope.ServiceProvider.GetRequiredService<IApplicationContext>();

                var logService =
                    scope.ServiceProvider.GetRequiredService<IlogARBackgroudProcessService>();

                var user = context?.User as CurrentUser;

                appContext.SetRunContext(
                    user,
                    context?.CompanyGroupID,
                    context?.CompanyID,
                    context?.CompanyGroupName);

                using var uowAR =
                    _unitOfWorkFactory.Create(ConnectionStringKey.TBIGSYSDB01_TBGARSystem);

                var entity = await logService.GetByPKAsync(uowAR, jobId);
                if (entity == null) return;

                entity.Status = "COMPLETED";
                entity.Progress = 100;
                entity.Message = message;
                entity.FinishedDate = DateTime.UtcNow;

                await logService.UpdateAsync(uowAR, entity);
                await uowAR.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                // ❗ PENTING: JANGAN THROW
                // logging failure must NOT kill worker
                Console.WriteLine($"[CompleteAsync FAILED] JobId={jobId} {ex}");
            }
        }


        public async Task FailAsync(long jobId, Exception ex, BackgroundRunContext context)
        {
            try
            {
                using var scope = _scopeFactory.CreateScope();
                var appContext = scope.ServiceProvider.GetRequiredService<IApplicationContext>();
                var logService = scope.ServiceProvider.GetRequiredService<IlogARBackgroudProcessService>();
                var user = context?.User as CurrentUser;

                appContext.SetRunContext(
                    user,
                    context?.CompanyGroupID,
                    context?.CompanyID,
                    context?.CompanyGroupName);

                using var uowAR = _unitOfWorkFactory.Create(ConnectionStringKey.TBIGSYSDB01_TBGARSystem);
                var entity = await logService.GetByPKAsync(uowAR, jobId);
                if (entity == null) return;

                entity.Status = "FAILED";

                var fullMessage = ex.ToString();
                entity.Message = fullMessage.Length > 4000
                    ? fullMessage.Substring(0, 4000)
                    : fullMessage;

                entity.FinishedDate = DateTime.UtcNow;

                await logService.UpdateAsync(uowAR, entity);
                await uowAR.SaveChangesAsync();
            }
            catch (Exception loggingEx)
            {
                Console.WriteLine($"[FailAsync FAILED] JobId={jobId} {loggingEx}");
            }
        }
    }
}
