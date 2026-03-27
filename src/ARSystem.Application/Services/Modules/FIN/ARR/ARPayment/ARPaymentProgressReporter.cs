using ARSystem.Application.DTOs.FIN.ARPayment;
using ARSystem.Domain.Models;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace ARSystem.Application.Services.Modules.FIN.ARR.ARPayment
{
    public class ARPaymentProgressReporter
    {
        private readonly IConnectionMultiplexer _redis;
        private IDatabase _redisDb;

        public ARPaymentProgressReporter(IConnectionMultiplexer redis)
        {
            _redis = redis;
            _redisDb = redis?.GetDatabase();
        }

        public void SetupCancellationHandler(CancellationToken cancellationToken, string redisKey)
        {
            cancellationToken.Register(() =>
            {
                _ = SaveProgressToRedis(redisKey, 0, "Validation cancelled", "Canceled");
            });
        }

        public async Task ReportProgress(
            IProgress<RealtimeProgressDto> realtimeProgress,
            string redisKey,
            int percent,
            string message,
            string status = "Running")
        {
            realtimeProgress?.Report(new RealtimeProgressDto(percent, message, null));

            if (_redisDb != null)
            {
                await SaveProgressToRedis(redisKey, percent, message, status);
            }
        }

        public async Task ReportProgress(
            IProgress<RealtimeProgressDto> realtimeProgress,
            string redisKey,
            int percent,
            string message,
            string status,
            List<ARPaymentValidationRowDto> records)
        {
            realtimeProgress?.Report(new RealtimeProgressDto(percent, message, null));

            if (_redisDb != null)
            {
                await SaveProgressToRedis(redisKey, percent, message, status, records, false);
            }
        }

        private async Task SaveProgressToRedis(
            string redisKey,
            int percent,
            string message,
            string status = "Running",
            List<ARPaymentValidationRowDto> records = null,
            bool append = false)
        {
            if (_redisDb == null) return;

            if (append && records != null)
            {
                var existingJson = await _redisDb.StringGetAsync(redisKey);
                if (existingJson.HasValue)
                {
                    var existingPayload = JsonSerializer.Deserialize<BulkyValidationProgressDto>(existingJson);
                    if (existingPayload?.Records != null && existingPayload.Records.Count > 0)
                    {
                        records = existingPayload.Records.Concat(records).ToList();
                    }
                }
            }

            var payload = new BulkyValidationProgressDto
            {
                ProcessId = redisKey.Split(':').Last(),
                Status = status,
                Percent = percent,
                Message = message,
                Records = records ?? new List<ARPaymentValidationRowDto>(),
                Append = append
            };

            await _redisDb.StringSetAsync(
                redisKey,
                JsonSerializer.Serialize(payload, new JsonSerializerOptions
                {
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                }),
                TimeSpan.FromMinutes(30));
        }
    }
}