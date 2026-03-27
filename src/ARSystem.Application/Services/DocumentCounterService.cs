using Dapper;
using ARSystem.Application.Interfaces;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Enums;
using ARSystem.Domain.Models;
using ARSystem.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Data;
using System.Text.RegularExpressions;

namespace ARSystem.Application.Services
{
    public class DocumentCounterService : IDocumentCounterService
    {
        private readonly ImstDocumentCounterService _mstDocumentCounter;
        private readonly ImstDocumentCounterTemplatesService _mstDocumentTemplatesCounter;
        private readonly IUnitOfWorkFactory _unitOfWorkFactory;

        public DocumentCounterService(
            IUnitOfWorkFactory unitOfWorkFactory,
            IServiceProvider serviceProvider,
            IApplicationContext applicationContext)
        {
            _unitOfWorkFactory = unitOfWorkFactory ?? throw new ArgumentNullException(nameof(unitOfWorkFactory));
            _mstDocumentCounter = serviceProvider.GetRequiredService<ImstDocumentCounterService>();
            _mstDocumentTemplatesCounter = serviceProvider.GetRequiredService<ImstDocumentCounterTemplatesService>();
        }

        public async Task<string> GenerateNumber(DocumentCounterType type, Dictionary<DocumentCounterVariableKey, object> context)
        {
            var result = await GenerateBulkNumbersAsync(type, context, 1);
            return result.FirstOrDefault();
        }

        public async Task<List<string>> GenerateBulkNumbersAsync(DocumentCounterType type, Dictionary<DocumentCounterVariableKey, object> context, int quantity)
        {
            var stringContext = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

            if (context != null)
            {
                foreach (var kvp in context)
                {
                    stringContext[kvp.Key.GetDbCode()] = kvp.Value.ToString() ?? "";
                }
            }

            var now = DateTime.Now;
            stringContext["YYYY"] = now.ToString("yyyy");
            stringContext["YY"] = now.ToString("yy");
            stringContext["MM"] = now.ToString("MM");
            stringContext["DD"] = now.ToString("dd");

            string docCode = type.GetDbCode();
            var templates = await _mstDocumentTemplatesCounter.GetListAsync(filter: x => x.DocCode == docCode && x.IsActive == true);
            var template = templates.FirstOrDefault();

            if (template == null)
                throw new InvalidOperationException($"Document Template '{docCode}' not found or inactive.");

            string counterKey = BuildCounterKey(docCode, template.ResetRule, stringContext);

            long startSeq = await ReserveSequenceAsync(counterKey, quantity);

            var results = new List<string>();
            for (int i = 0; i < quantity; i++)
            {
                long currentSeq = startSeq + i;
                results.Add(ApplyFormat(template.FormatString, stringContext, currentSeq));
            }

            return results;
        }


        private async Task<long> ReserveSequenceAsync(string counterKey, int size)
        {
            using (var uow = _unitOfWorkFactory.Create())
            {
                var dbContext = uow.Context;
                var connection = dbContext.Database.GetDbConnection();

                if (connection.State != ConnectionState.Open)
                    await connection.OpenAsync();

                var result = await connection.QueryFirstOrDefaultAsync<CounterResult>(
                    "sp_DocumentCounterNextSequence",
                    new { CounterKey = counterKey, BatchSize = size },
                    commandType: CommandType.StoredProcedure
                );

                return result?.StartSequence ?? 1;
            }
        }

        private string BuildCounterKey(string docCode, string resetRule, Dictionary<string, string> context)
        {
            var keyParts = new List<string> { docCode };

            if (!string.IsNullOrEmpty(resetRule))
            {
                var rules = resetRule.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
                foreach (var rule in rules)
                {
                    string key = rule.Trim();
                    if (context.TryGetValue(key, out string val))
                        keyParts.Add(val);
                    else
                        throw new ArgumentException($"ResetRule '{rule}' needed for {docCode} but not provided in Context.");
                }
            }
            return string.Join("-", keyParts);
        }

        private string ApplyFormat(string format, Dictionary<string, string> context, long seqVal)
        {
            string result = Regex.Replace(format, @"\{(\w+)\}", match =>
            {
                string key = match.Groups[1].Value;
                if (key.StartsWith("SEQ")) return match.Value;

                return context.ContainsKey(key) ? context[key] : match.Value;
            });

            result = Regex.Replace(result, @"\{SEQ:(\d+)\}", match =>
            {
                if (int.TryParse(match.Groups[1].Value, out int len))
                {
                    return seqVal.ToString().PadLeft(len, '0');
                }
                return seqVal.ToString();
            });

            return result;
        }
    }

}
