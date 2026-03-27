using ARSystem.Application.Interfaces.Entities;
using ARSystem.Domain.Models.Datatables;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Linq.Expressions;

namespace ARSystem.API.Dashboard.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class GeneralController<TService, TEntity> : ControllerBase where TService : IBaseService<TEntity> where TEntity : class
    {
        private readonly TService _service;

        public GeneralController(TService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var items = await _service.GetListAsync();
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
    }

    public class BulkRequest<TEntity>
    {
        public List<TEntity> Entities { get; set; } = new();
        public List<string> ConflictColumns { get; set; } = new();
    }

}
