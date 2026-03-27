using ARSystem.Application.Interfaces.Entities;
using ARSystem.Domain.Models.Datatables;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Collections;
using System.Linq.Dynamic.Core;
using System.Linq.Expressions;
using System.Reflection;
using System.Security.Principal;
using static Dapper.SqlMapper;

namespace ARSystem.API.Master.Controllers
{
    public class ParameterReplacer : ExpressionVisitor
    {
        private readonly ParameterExpression _parameter;

        public ParameterReplacer(ParameterExpression parameter)
        {
            _parameter = parameter;
        }

        protected override Expression VisitParameter(ParameterExpression node)
        {
            return _parameter;
        }
    }

    [Route("[controller]")]
    [ApiController]

    public class GeneralController<TService, TEntity> : ControllerBase
        where TService : IBaseService<TEntity>
        where TEntity : class
    {
        private readonly TService _service;

        public GeneralController(TService service)
        {
            _service = service;
        }

        [HttpGet]
        //public virtual async Task<IActionResult> Get()
        public async Task<IActionResult> Get(
            string? filter = null, // Example: "Name eq 'Item1', Price eq 100"
            string? orderBy = null  // Example: "Name asc, Price desc"
        )
        {
            /*
                 eq = equal (sama dengan)

                gt = greater than (lebih besar dari)

                lt = less than (kurang dari)

                ge = greater than or equal to (lebih besar atau sama dengan)

                le = less than or equal to (kurang dari atau sama dengan)

                ne = not equal (tidak sama dengan)
            */

            //var items = await _service.GetListAsync();
            var filters = ParseFilter(filter);
            var orderByClauses = ParseOrderBy(orderBy);

            var items = await _service.GetListAsync(
                    filters,
                    orderByClauses
                );
            return Ok(items);
        }

        [HttpGet("{id}")]
        //public async Task<IActionResult> GetById(string id)
        //{
        //    var item = await _service.GetByPKAsync(id);
        //    if (item == null) return NotFound();
        //    return Ok(item);
        //}
        public async Task<IActionResult> GetById(string id)
        {
            if (id == null) return BadRequest("ID cannot be null.");

            // Cek apakah ID bertipe int
            if (int.TryParse(id, out int intId))
            {
                var item = await _service.GetByPKAsync(intId);
                if (item == null) return NotFound();
                return Ok(item);
            }

            // Cek apakah ID bertipe long (BIGINT)
            if (long.TryParse(id, out long longId))
            {
                var item = await _service.GetByPKAsync(longId);
                if (item == null) return NotFound();
                return Ok(item);
            }

            // Jika ID adalah string biasa
            var stringItem = await _service.GetByPKAsync(id);
            if (stringItem == null) return NotFound();
            return Ok(stringItem);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] TEntity entity)
        {
            await _service.AddAsync(entity);
            return Ok(entity);
        }

        [HttpPut]
        public async Task<IActionResult> Put([FromBody] TEntity entity)
        {
            await _service.UpdateAsync(entity);
            return Ok(entity);
        }

        [HttpPost("bulk")]
        public async Task<IActionResult> PostBulk([FromBody] List<TEntity> entities)
        {
            await _service.AddBulkAsync(entities);
            return Ok(entities);
        }

        [HttpPut("bulk")]
        public async Task<IActionResult> PutBulk([FromBody] List<TEntity> entities)
        {
            await _service.UpdateBulkAsync(entities);
            return Ok();
        }

        [HttpPost("upsert")]
        public async Task<IActionResult> Upsert([FromBody] BulkRequest<TEntity> request)
        {
            if (request.ConflictColumns == null || request.ConflictColumns.Count == 0)
            {
                await _service.BulkInsertOrUpdateAsync(request.Entities);
            }
            else
            {
                await _service.BulkInsertOrUpdateAsync(request.Entities, request.ConflictColumns);
            }

            return Ok(request.Entities);
        }


        [HttpPut("synchronize")]
        public async Task<IActionResult> synchronize([FromBody] BulkRequest<TEntity> request)
        {
            if (request.ConflictColumns == null || request.ConflictColumns.Count == 0)
            {
                await _service.BulkSynchronizeAsync(request.Entities);
            }
            else
            {
                await _service.BulkSynchronizeAsync(request.Entities, request.ConflictColumns);
            }

            return Ok(request.Entities);
        }

        public async Task<IActionResult> ExecuteGrid<TRequest>(
                                                                TRequest request,
                                                                Func<TRequest, Expression<Func<TEntity, bool>>?>? buildCustomFilter = null
                                                            ) where TRequest : DataTablesRequest
        {
            var result = await _service.GetDataForDataTablesAsync(request, buildCustomFilter);
            return Ok(result);
        }

        private List<string> SplitFilter(string filter)
        {
            var result = new List<string>();
            var depth = 0;
            var start = 0;

            for (int i = 0; i < filter.Length; i++)
            {
                if (filter[i] == '(') depth++;
                else if (filter[i] == ')') depth--;
                else if (filter[i] == ',' && depth == 0)
                {
                    result.Add(filter.Substring(start, i - start));
                    start = i + 1;
                }
            }

            result.Add(filter.Substring(start));
            return result;
        }

        private Expression<Func<TEntity, bool>> ParseFilter(string? filter)
        {
            if (string.IsNullOrEmpty(filter)) return x => true;

            var filterParts = SplitFilter(filter);
            Expression<Func<TEntity, bool>> combinedExpression = x => true;

            foreach (var part in filterParts)
            {
                var trimmedPart = part.Trim();
                Expression<Func<TEntity, bool>> currentExpression = null;

                if (trimmedPart.Contains(" in ", StringComparison.OrdinalIgnoreCase))
                {
                    var parts = trimmedPart.Split(new[] { " in " }, StringSplitOptions.None);
                    currentExpression = CreateInExpression(parts[0].Trim(), parts[1].Trim());
                }
                else if (trimmedPart.Contains(" eq "))
                {
                    var parts = trimmedPart.Split(new string[] { " eq " }, StringSplitOptions.None);
                    currentExpression = CreateEqualExpression(parts[0].Trim(), parts[1].Trim('\''));
                }
                else if (trimmedPart.Contains(" ne "))
                {
                    var parts = trimmedPart.Split(new string[] { " ne " }, StringSplitOptions.None);
                    currentExpression = CreateNotEqualExpression(parts[0].Trim(), parts[1].Trim('\''));
                }
                else if (trimmedPart.Contains(" gt "))
                {
                    var parts = trimmedPart.Split(new string[] { " gt " }, StringSplitOptions.None);
                    currentExpression = CreateGreaterThanExpression(parts[0].Trim(), parts[1].Trim('\''));
                }
                else if (trimmedPart.Contains(" ge "))
                {
                    var parts = trimmedPart.Split(new string[] { " ge " }, StringSplitOptions.None);
                    currentExpression = CreateGreaterOrEqualExpression(parts[0].Trim(), parts[1].Trim('\''));
                }
                else if (trimmedPart.Contains(" lt "))
                {
                    var parts = trimmedPart.Split(new string[] { " lt " }, StringSplitOptions.None);
                    currentExpression = CreateLessThanExpression(parts[0].Trim(), parts[1].Trim('\''));
                }
                else if (trimmedPart.Contains(" le "))
                {
                    var parts = trimmedPart.Split(new string[] { " le " }, StringSplitOptions.None);
                    currentExpression = CreateLessOrEqualExpression(parts[0].Trim(), parts[1].Trim('\''));
                }

                if (currentExpression != null)
                    combinedExpression = CombineExpressions(combinedExpression, currentExpression);
            }

            return combinedExpression;
        }


        // Fungsi untuk menggabungkan dua ekspresi dengan AND (&&)
        private Expression<Func<TEntity, bool>> CombineExpressions(
            Expression<Func<TEntity, bool>> expr1,
            Expression<Func<TEntity, bool>> expr2)
        {
            var parameter = Expression.Parameter(typeof(TEntity), "x");

            var left = new ParameterReplacer(parameter).Visit(expr1.Body);
            var right = new ParameterReplacer(parameter).Visit(expr2.Body);

            var body = Expression.AndAlso(left, right);
            return Expression.Lambda<Func<TEntity, bool>>(body, parameter);
        }

        private Expression<Func<TEntity, bool>> CreateEqualExpression(string field, string value)
        {
            var param = Expression.Parameter(typeof(TEntity), "x");
            var property = Expression.Property(param, field);

            if (string.IsNullOrWhiteSpace(value) || value.Equals("null", StringComparison.OrdinalIgnoreCase))
            {
                return Expression.Lambda<Func<TEntity, bool>>(
                    Expression.Equal(property, Expression.Constant(null, property.Type)),
                    param
                );
            }

            var typedValue = ConvertToPropertyType(property.Type, value);
            var constant = Expression.Constant(typedValue, GetTargetType(property.Type));
            var body = Expression.Equal(NormalizeLeft(property), constant);

            return Expression.Lambda<Func<TEntity, bool>>(body, param);
        }

        private Expression<Func<TEntity, bool>> CreateNotEqualExpression(string field, string value)
        {
            var param = Expression.Parameter(typeof(TEntity), "x");
            var property = Expression.Property(param, field);

            if (string.IsNullOrWhiteSpace(value) || value.Equals("null", StringComparison.OrdinalIgnoreCase))
            {
                return Expression.Lambda<Func<TEntity, bool>>(
                    Expression.NotEqual(property, Expression.Constant(null, property.Type)),
                    param
                );
            }

            var typedValue = ConvertToPropertyType(property.Type, value);
            var constant = Expression.Constant(typedValue, GetTargetType(property.Type));
            var body = Expression.NotEqual(NormalizeLeft(property), constant);

            return Expression.Lambda<Func<TEntity, bool>>(body, param);
        }

        private Expression<Func<TEntity, bool>> CreateGreaterThanExpression(string field, string value)
        {
            var param = Expression.Parameter(typeof(TEntity), "x");
            var property = Expression.Property(param, field);

            var typedValue = ConvertToPropertyType(property.Type, value);
            var constant = Expression.Constant(typedValue, GetTargetType(property.Type));
            var body = Expression.GreaterThan(NormalizeLeft(property), constant);

            return Expression.Lambda<Func<TEntity, bool>>(body, param);
        }

        private Expression<Func<TEntity, bool>> CreateLessThanExpression(string field, string value)
        {
            var param = Expression.Parameter(typeof(TEntity), "x");
            var property = Expression.Property(param, field);

            var typedValue = ConvertToPropertyType(property.Type, value);
            var constant = Expression.Constant(typedValue, GetTargetType(property.Type));
            var body = Expression.LessThan(NormalizeLeft(property), constant);

            return Expression.Lambda<Func<TEntity, bool>>(body, param);
        }

        private Expression<Func<TEntity, bool>> CreateGreaterOrEqualExpression(string field, string value)
        {
            var param = Expression.Parameter(typeof(TEntity), "x");
            var property = Expression.Property(param, field);

            var typedValue = ConvertToPropertyType(property.Type, value);
            var constant = Expression.Constant(typedValue, GetTargetType(property.Type));
            var body = Expression.GreaterThanOrEqual(NormalizeLeft(property), constant);

            return Expression.Lambda<Func<TEntity, bool>>(body, param);
        }

        private Expression<Func<TEntity, bool>> CreateLessOrEqualExpression(string field, string value)
        {
            var param = Expression.Parameter(typeof(TEntity), "x");
            var property = Expression.Property(param, field);

            var typedValue = ConvertToPropertyType(property.Type, value);
            var constant = Expression.Constant(typedValue, GetTargetType(property.Type));
            var body = Expression.LessThanOrEqual(NormalizeLeft(property), constant);

            return Expression.Lambda<Func<TEntity, bool>>(body, param);
        }

        private Expression<Func<TEntity, bool>> CreateInExpression(string field, string value)
        {
            value = value.Trim().Trim('(', ')');

            var values = value
                .Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(v => v.Trim().Trim('\''))
                .ToList();

            var param = Expression.Parameter(typeof(TEntity), "x");
            var property = Expression.Property(param, field);
            var targetType = GetTargetType(property.Type);

            Expression? body = null;

            foreach (var val in values)
            {
                var typedValue = ConvertToPropertyType(property.Type, val);
                var constant = Expression.Constant(typedValue, targetType);

                var equal = Expression.Equal(
                    NormalizeLeft(property),
                    constant
                );

                body = body == null
                    ? equal
                    : Expression.OrElse(body, equal);
            }

            return Expression.Lambda<Func<TEntity, bool>>(body!, param);
        }


        private static Type GetTargetType(Type type)
        {
            return Nullable.GetUnderlyingType(type) ?? type;
        }

        // Helper: konversi string ke tipe property
        private object ConvertToPropertyType(Type propertyType, string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return null!;

            var targetType = Nullable.GetUnderlyingType(propertyType) ?? propertyType;

            if (targetType.IsEnum)
                return Enum.Parse(targetType, value, true);

            if (targetType == typeof(Guid))
                return Guid.Parse(value);

            return Convert.ChangeType(value, targetType);
        }

        private Expression NormalizeLeft(Expression property)
        {
            var targetType = GetTargetType(property.Type);
            return property.Type != targetType
                ? Expression.Convert(property, targetType)
                : property;
        }

        private static LambdaExpression GetPropertyExpression(string propertyName, Type entityType)
        {
            var param = Expression.Parameter(entityType, "x");
            var property = Expression.Property(param, propertyName);

            // kembalikan LambdaExpression yang typed sesuai property
            var lambdaType = typeof(Func<,>).MakeGenericType(entityType, property.Type);
            return Expression.Lambda(lambdaType, property, param);
        }

        private Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>> ParseOrderBy(string? orderBy)
        {
            if (string.IsNullOrEmpty(orderBy))
                return q => q.OrderBy(x => 0);

            var orderParts = orderBy.Split(',', StringSplitOptions.RemoveEmptyEntries);
            Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>>? firstOrder = null;

            for (int i = 0; i < orderParts.Length; i++)
            {
                var part = orderParts[i].Trim();
                bool descending = part.EndsWith(" desc", StringComparison.OrdinalIgnoreCase);
                string propertyName = part
                    .Replace(" desc", "", StringComparison.OrdinalIgnoreCase)
                    .Replace(" asc", "", StringComparison.OrdinalIgnoreCase)
                    .Trim();

                var propInfo = typeof(TEntity)
                    .GetProperty(propertyName, BindingFlags.IgnoreCase | BindingFlags.Public | BindingFlags.Instance);
                if (propInfo == null)
                    continue;

                var expr = GetPropertyExpression(propertyName, typeof(TEntity));

                if (i == 0)
                {
                    firstOrder = descending
                        ? (Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>>)(q =>
                            (IOrderedQueryable<TEntity>)Queryable.OrderByDescending(q, (dynamic)expr))
                        : (q => (IOrderedQueryable<TEntity>)Queryable.OrderBy(q, (dynamic)expr));
                }
                else
                {
                    var prevOrder = firstOrder;
                    firstOrder = descending
                        ? (q => (IOrderedQueryable<TEntity>)Queryable.ThenByDescending(prevOrder(q), (dynamic)expr))
                        : (q => (IOrderedQueryable<TEntity>)Queryable.ThenBy(prevOrder(q), (dynamic)expr));
                }
            }

            return firstOrder ?? (q => q.OrderBy(x => 0));
        }




        // Fungsi untuk mendapatkan ekspresi properti berdasarkan nama properti
        private static LambdaExpression GetPropertyExpression(string propertyName)
        {
            var param = Expression.Parameter(typeof(TEntity), "x");
            var property = Expression.Property(param, propertyName);
            return Expression.Lambda(property, param); // tipe asli tanpa convert
        }




    }

    public class BulkRequest<TEntity>
    {
        public List<TEntity> Entities { get; set; } = new();
        public List<string> ConflictColumns { get; set; } = new();
    }

    
}
