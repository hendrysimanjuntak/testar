using ARSystem.Application.Interfaces;
using ARSystem.Application.Interfaces.Entities;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Application.Security;
using ARSystem.Domain.Enums;
using ARSystem.Domain.Helpers;
using ARSystem.Domain.Interfaces;
using ARSystem.Domain.Models;
using ARSystem.Domain.Models.Datatables;
using ARSystem.Infrastructure.Data;
using ARSystem.Infrastructure.Interfaces;
using Dapper;
using DocumentFormat.OpenXml.InkML;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Linq.Expressions;
using System.Security;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Application.Services.Entities
{
    public class BaseService<T> : IBaseService<T> where T : class
    {
        protected readonly IRepository<T>? _repository;
        protected readonly IUnitOfWorkFactory _unitOfWorkFactory;
        protected readonly IServiceProvider _serviceProvider;
        //protected string _connectionKey;
        protected ConnectionStringKey _connectionKey;
        protected readonly IApplicationContext _applicationContext;

        public BaseService(IUnitOfWorkFactory unitOfWorkFactory, IServiceProvider serviceProvider, IApplicationContext applicationContext, ConnectionStringKey connectionKey = ConnectionStringKey.TBIGSYSDB01_TBGARSystem)
        {
            _unitOfWorkFactory = unitOfWorkFactory;
            _applicationContext = applicationContext ?? throw new ArgumentNullException(nameof(applicationContext));
            _serviceProvider = serviceProvider;
            _connectionKey = connectionKey;
        }

        public ConnectionStringKey ConnectionStringName
        {
            get => _connectionKey;
            set => _connectionKey = value;
        }

        public async Task<T> GetByPKAsync(params object[] keyValues)
        {
            using (var unitOfWork = _unitOfWorkFactory.Create(_connectionKey))
            {
                var entity = await unitOfWork.GetRepository<T>().GetByPKAsync(keyValues);

                // Validasi setelah pengambilan data (karena FindAsync tidak pakai IQueryable)
                if (entity != null && typeof(ITenantAwareEntity).IsAssignableFrom(typeof(T)))
                {
                    await ValidateTenantAccess(entity, isNewEntity: false);
                }
                return entity;
            }
        }
        public async Task<T> GetByPKAsync(IUnitOfWork unitOfWork, params object[] keyValues)
        {
            var entity = await unitOfWork.GetRepository<T>().GetByPKAsync(keyValues);

            // Validasi setelah pengambilan data (karena FindAsync tidak pakai IQueryable)
            if (entity != null && typeof(ITenantAwareEntity).IsAssignableFrom(typeof(T)))
            {
                await ValidateTenantAccess(entity, isNewEntity: false);
            }
            return entity;
        }

        public IUnitOfWork CreateUnitOfWork()
        {
            return _unitOfWorkFactory.Create(_connectionKey);
        }

        public IQueryable<T> GetListAsIQueryable(
         IUnitOfWork unitOfWork,
         Expression<Func<T, bool>>? filter = null,
         Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null,
         string includeProperties = "")
        {
            IQueryable<T> query = unitOfWork.GetRepository<T>().GetListQuery().AsNoTracking();

            query = AppendTenantFilter(query);

            if (filter != null)
                query = query.Where(filter);

            foreach (var includeProperty in includeProperties.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
            {
                query = query.Include(includeProperty.Trim());
            }

            if (orderBy != null)
                query = orderBy(query);

            return query;
        }

        public async Task<IEnumerable<T>> GetListAsync(Expression<Func<T, bool>>? filter = null,
                                        Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null,
                                        string includeProperties = "")
        {
            using (var unitOfWork = _unitOfWorkFactory.Create(_connectionKey))
            {
                //return await unitOfWork.GetRepository<T>().GetListAsync(filter, orderBy, includeProperties);
                IQueryable<T> query = unitOfWork.GetRepository<T>().GetListQuery(); // Dapatkan IQueryable mentah dari Repository
                query = AppendTenantFilter(query); // Terapkan filter tenant

                // Terapkan filter tambahan jika ada
                if (filter != null) { query = query.Where(filter); }

                // Terapkan include properties
                foreach (var includeProperty in includeProperties.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
                {
                    query = query.Include(includeProperty.Trim());
                }

                // Terapkan order by
                if (orderBy != null) { query = orderBy(query); }

                return await query.ToListAsync();
            }
        }

        public async Task<IEnumerable<T>> GetListAsync(IUnitOfWork unitOfWork,
                                        Expression<Func<T, bool>>? filter = null,
                                        Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null,
                                        string includeProperties = "")
        {
            //return await unitOfWork.GetRepository<T>().GetListAsync(filter, orderBy, includeProperties);

            IQueryable<T> query = unitOfWork.GetRepository<T>().GetListQuery(); // Dapatkan IQueryable mentah dari Repository
            query = AppendTenantFilter(query); // Terapkan filter tenant

            // Terapkan filter tambahan jika ada
            if (filter != null) { query = query.Where(filter); }

            // Terapkan include properties
            foreach (var includeProperty in includeProperties.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
            {
                query = query.Include(includeProperty.Trim());
            }

            // Terapkan order by
            if (orderBy != null) { query = orderBy(query); }

            return await query.ToListAsync();
        }

        public async Task<int> GetCountAsync(Expression<Func<T, bool>>? filter = null)
        {
            using (var unitOfWork = _unitOfWorkFactory.Create(_connectionKey))
            {
                IQueryable<T> query = unitOfWork.GetRepository<T>().GetListQuery();
                query = AppendTenantFilter(query);
                if (filter != null) { query = query.Where(filter); }
                return await query.CountAsync();
            }
        }

        public async Task<int> GetCountAsync(IUnitOfWork unitOfWork, Expression<Func<T, bool>>? filter = null)
        {
            //return await unitOfWork.GetRepository<T>().GetCountAsync(filter);
            IQueryable<T> query = unitOfWork.GetRepository<T>().GetListQuery();
            query = AppendTenantFilter(query);
            if (filter != null) { query = query.Where(filter); }
            return await query.CountAsync();
        }

        public async Task<IPagedList<T>> GetPagedAsync(int pageIndex, int pageSize,
                                        Expression<Func<T, bool>>? filter = null,
                                        Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null,
                                        string includeProperties = "")
        {
            //using (var unitOfWork = _unitOfWorkFactory.Create(_connectionKey))
            //{
            //    return await unitOfWork.GetRepository<T>().GetPagedAsync(pageIndex, pageSize, filter, orderBy, includeProperties);
            //}
            using (var unitOfWork = _unitOfWorkFactory.Create(_connectionKey))
            {
                IQueryable<T> query = unitOfWork.GetRepository<T>().GetListQuery();
                query = AppendTenantFilter(query);
                if (filter != null) { query = query.Where(filter); }

                // Hitung total sebelum paginasi
                var totalCount = await query.CountAsync();

                // Terapkan include properties
                foreach (var includeProperty in includeProperties.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
                {
                    query = query.Include(includeProperty.Trim());
                }

                // Terapkan order by
                if (orderBy != null)
                {
                    query = orderBy(query);
                }
                else
                {
                    // Tambahkan default order jika tidak ada (penting untuk Skip/Take yang konsisten)
                    // Asumsi ada properti "ID" atau "Id"
                    var idProperty = typeof(T).GetProperty("ID") ?? typeof(T).GetProperty("Id");
                    if (idProperty != null)
                    {
                        query = query.OrderBy(e => EF.Property<object>(e, idProperty.Name));
                    }
                    else
                    {
                        throw new InvalidOperationException($"Cannot paginate entity {typeof(T).Name} without an 'ID' property or explicit orderBy function.");
                    }
                }

                var items = await query.Skip((pageIndex - 1) * pageSize).Take(pageSize).ToListAsync();

                return new PagedList<T>(items, totalCount, pageIndex, pageSize);
            }
        }

        public async Task<IPagedList<T>> GetPagedAsync(IUnitOfWork unitOfWork,
                                        int pageIndex, int pageSize,
                                        Expression<Func<T, bool>>? filter = null,
                                        Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null,
                                        string includeProperties = "")
        {
            //return await unitOfWork.GetRepository<T>().GetPagedAsync(pageIndex, pageSize, filter, orderBy, includeProperties);
            IQueryable<T> query = unitOfWork.GetRepository<T>().GetListQuery();
            query = AppendTenantFilter(query);
            if (filter != null) { query = query.Where(filter); }

            // Hitung total sebelum paginasi
            var totalCount = await query.CountAsync();

            // Terapkan include properties
            foreach (var includeProperty in includeProperties.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
            {
                query = query.Include(includeProperty.Trim());
            }

            // Terapkan order by
            if (orderBy != null)
            {
                query = orderBy(query);
            }
            else
            {
                // Tambahkan default order jika tidak ada (penting untuk Skip/Take yang konsisten)
                // Asumsi ada properti "ID" atau "Id"
                var idProperty = typeof(T).GetProperty("ID") ?? typeof(T).GetProperty("Id");
                if (idProperty != null)
                {
                    query = query.OrderBy(e => EF.Property<object>(e, idProperty.Name));
                }
                else
                {
                    throw new InvalidOperationException($"Cannot paginate entity {typeof(T).Name} without an 'ID' property or explicit orderBy function.");
                }
            }

            var items = await query.Skip((pageIndex - 1) * pageSize).Take(pageSize).ToListAsync();

            return new PagedList<T>(items, totalCount, pageIndex, pageSize);
        }

        public async Task AddAsync(T entity)
        {
            //using (var unitOfWork = _unitOfWorkFactory.Create(_connectionKey))
            //{
            //    try
            //    {
            //        await unitOfWork.GetRepository<T>().AddAsync(entity);
            //        await unitOfWork.CommitAsync();
            //    }
            //    catch
            //    {
            //        throw;
            //    }
            //}
            await ValidateTenantAccess(entity, isNewEntity: true); // Validasi keamanan dulu
            SetAuditAndTenantFieldsOnAdd(ref entity); // Isi audit & tenant ID

            using (var unitOfWork = _unitOfWorkFactory.Create(_connectionKey))
            {
                await unitOfWork.GetRepository<T>().AddAsync(entity);
                await unitOfWork.CommitAsync();
            }
        }

        public async Task AddAsync(IUnitOfWork unitOfWork, T entity)
        {
            //await unitOfWork.GetRepository<T>().AddAsync(entity);
            await ValidateTenantAccess(entity, isNewEntity: true); // Validasi keamanan dulu
            SetAuditAndTenantFieldsOnAdd(ref entity); // Isi audit & tenant ID

            await unitOfWork.GetRepository<T>().AddAsync(entity);
        }


        public async Task AddBulkAsync(IEnumerable<T> entities)
        {
            //using (var unitOfWork = _unitOfWorkFactory.Create(_connectionKey))
            //{
            //    await unitOfWork.GetRepository<T>().AddBulkAsync(entities);
            //    await unitOfWork.CommitAsync(true);
            //}

            var entityList = entities.ToList();

            foreach (var entity in entityList)
            {
                await ValidateTenantAccess(entity, isNewEntity: true);
                var tempEntity = entity; // Salin untuk passed by ref
                SetAuditAndTenantFieldsOnAdd(ref tempEntity);
            }

            using (var unitOfWork = _unitOfWorkFactory.Create(_connectionKey))
            {
                await unitOfWork.GetRepository<T>().AddBulkAsync(entityList);
                await unitOfWork.CommitAsync(true);
            }
        }

        public async Task AddBulkAsync(IUnitOfWork unitOfWork, IEnumerable<T> entities)
        {
            //await unitOfWork.GetRepository<T>().AddBulkAsync(entities);

            var entityList = entities.ToList();

            foreach (var entity in entityList)
            {
                await ValidateTenantAccess(entity, isNewEntity: true);
                var tempEntity = entity; // Salin untuk passed by ref
                SetAuditAndTenantFieldsOnAdd(ref tempEntity);
            }

            await unitOfWork.GetRepository<T>().AddBulkAsync(entityList);
        }

        public async Task UpdateAsync(T entity)
        {
            //using (var unitOfWork = _unitOfWorkFactory.Create(_connectionKey))
            //{
            //    unitOfWork.GetRepository<T>().Update(entity);
            //    await unitOfWork.CommitAsync();
            //}

            await ValidateTenantAccess(entity, isNewEntity: false);
            SetAuditFieldsOnUpdate(ref entity);

            using (var unitOfWork = _unitOfWorkFactory.Create(_connectionKey))
            {
                unitOfWork.GetRepository<T>().Update(entity);
                await unitOfWork.CommitAsync();
            }
        }

        public async Task UpdateAsync(IUnitOfWork unitOfWork, T entity)
        {
            //unitOfWork.GetRepository<T>().Update(entity);
            await ValidateTenantAccess(entity, isNewEntity: false);
            SetAuditFieldsOnUpdate(ref entity);
            unitOfWork.GetRepository<T>().Update(entity);
        }

        public async Task UpdateBulkAsync(IEnumerable<T> entities)
        {
            //using (var unitOfWork = _unitOfWorkFactory.Create(_connectionKey))
            //{
            //    await unitOfWork.GetRepository<T>().UpdateBulkAsync(entities);
            //    await unitOfWork.CommitAsync(true);
            //}

            var entityList = entities.ToList();

            foreach (var entity in entityList)
            {
                await ValidateTenantAccess(entity, isNewEntity: false);
                var tempEntity = entity;
                SetAuditFieldsOnUpdate(ref tempEntity);
            }

            using (var unitOfWork = _unitOfWorkFactory.Create(_connectionKey))
            {
                await unitOfWork.GetRepository<T>().UpdateBulkAsync(entityList);
                await unitOfWork.CommitAsync(true);
            }
        }

        public async Task UpdateBulkAsync(IUnitOfWork unitOfWork, IEnumerable<T> entities)
        {
            //unitOfWork.GetRepository<T>().UpdateBulkAsync(entities);
            var entityList = entities.ToList();

            foreach (var entity in entityList)
            {
                await ValidateTenantAccess(entity, isNewEntity: false);
                var tempEntity = entity;
                SetAuditFieldsOnUpdate(ref tempEntity);
            }

            await unitOfWork.GetRepository<T>().UpdateBulkAsync(entityList);
        }

        public async Task UpdateBulkAsync(IEnumerable<T> entities, IEnumerable<string> conflictColumns)
        {
            //using (var unitOfWork = _unitOfWorkFactory.Create(_connectionKey))
            //{
            //    await unitOfWork.GetRepository<T>().UpdateBulkAsync(entities);
            //    await unitOfWork.CommitAsync(true);
            //}

            var entityList = entities.ToList();

            foreach (var entity in entityList)
            {
                await ValidateTenantAccess(entity, isNewEntity: false);
                var tempEntity = entity;
                SetAuditFieldsOnUpdate(ref tempEntity);
            }

            using (var unitOfWork = _unitOfWorkFactory.Create(_connectionKey))
            {
                await unitOfWork.GetRepository<T>().UpdateBulkAsync(entityList, conflictColumns);
                await unitOfWork.CommitAsync(true);
            }
        }

        public async Task UpdateBulkAsync(IUnitOfWork unitOfWork, IEnumerable<T> entities, IEnumerable<string> conflictColumns)
        {
            //unitOfWork.GetRepository<T>().UpdateBulkAsync(entities);
            var entityList = entities.ToList();

            foreach (var entity in entityList)
            {
                await ValidateTenantAccess(entity, isNewEntity: false);
                var tempEntity = entity;
                SetAuditFieldsOnUpdate(ref tempEntity);
            }

            await unitOfWork.GetRepository<T>().UpdateBulkAsync(entityList, conflictColumns);
        }

        public async Task DeleteByPKAsync(params object[] keyValues)
        {
            using (var unitOfWork = _unitOfWorkFactory.Create(_connectionKey))
            {
                await unitOfWork.GetRepository<T>().DeleteByPKAsync(keyValues);
                await unitOfWork.CommitAsync();
            }
        }

        public async Task DeleteByPKAsync(IUnitOfWork unitOfWork, params object[] keyValues)
        {
            await unitOfWork.GetRepository<T>().DeleteByPKAsync(keyValues);
        }

        public async Task DeleteByFilterAsync(Expression<Func<T, bool>> filter)
        {
            using (var unitOfWork = _unitOfWorkFactory.Create(_connectionKey))
            {
                await unitOfWork.GetRepository<T>().DeleteByFilterAsync(filter);
                await unitOfWork.CommitAsync();
            }
        }

        public async Task DeleteByFilterAsync(IUnitOfWork unitOfWork, Expression<Func<T, bool>> filter)
        {
            await unitOfWork.GetRepository<T>().DeleteByFilterAsync(filter);
        }


        public async Task BulkInsertOrUpdateAsync(IEnumerable<T> entities)
        {
            //using (var unitOfWork = _unitOfWorkFactory.Create(_connectionKey))
            //{
            //    await unitOfWork.GetRepository<T>().BulkInsertOrUpdateAsync(entities);
            //    await unitOfWork.CommitAsync(true);
            //}

            var entityList = entities.ToList();

            foreach (var entity in entityList)
            {
                // Logic untuk menentukan apakah ini Add atau Update
                // Anda perlu cara untuk mengetahui apakah entitas sudah ada di DB (misal cek PK)
                // Ini bisa rumit untuk bulk, tapi kita akan asumsikan 'BulkInsertOrUpdateAsync' dari EFCore.BulkExtensions
                // yang akan menangani penentuan Add/Update berdasarkan PK.
                // Kita perlu mengisi audit fields sesuai kondisinya.

                // Jika ingin mengisi audit fields berdasarkan apakah itu insert atau update:
                // Opsi 1: Coba ambil dari DB dulu untuk setiap item (bisa lambat)
                // Opsi 2: Asumsikan default (misal, semua dianggap update kecuali PK 0/Guid.Empty)
                // Opsi 3 (paling umum untuk Bulk Upsert): Isi CreatedBy/Date jika PK 0/empty, else UpdatedBy/Date
                // Kita akan pakai opsi 3 untuk kesederhanaan.

                var tempEntity = entity; // Salin untuk passed by ref
                bool isNew = true; // Asumsi default, sesuaikan dengan cara cek PK Anda
                if (typeof(T).GetProperty("ID")?.GetValue(entity) is int intId && intId > 0) isNew = false;
                else if (typeof(T).GetProperty("Id")?.GetValue(entity) is Guid guidId && guidId != Guid.Empty) isNew = false;
                // Sesuaikan deteksi "isNew" dengan PK Anda

                if (isNew)
                {
                    await ValidateTenantAccess(tempEntity, isNewEntity: true);
                    SetAuditAndTenantFieldsOnAdd(ref tempEntity);
                }
                else
                {
                    await ValidateTenantAccess(tempEntity, isNewEntity: false);
                    SetAuditFieldsOnUpdate(ref tempEntity);
                }
            }

            using (var unitOfWork = _unitOfWorkFactory.Create(_connectionKey))
            {
                // Metode ini memerlukan `IUnitOfWork` untuk eksposur `_context`
                // Anda perlu pastikan metode GetRepository<T>().BulkInsertOrUpdateAsync
                // menerima `CoreDbContext` atau `DbSet` sebagai parameter, atau `unitOfWork.Context`
                // memiliki method BulkInsertOrUpdateAsync yang di-extend oleh EFCore.BulkExtensions.
                await unitOfWork.GetRepository<T>().BulkInsertOrUpdateAsync(entityList);
                await unitOfWork.CommitAsync(true);
            }
        }

        public async Task BulkInsertOrUpdateAsync(IUnitOfWork unitOfWork, IEnumerable<T> entities)
        {
            //await unitOfWork.GetRepository<T>().BulkInsertOrUpdateAsync(entities);
            var entityList = entities.ToList();

            foreach (var entity in entityList)
            {
                // Logic untuk menentukan apakah ini Add atau Update
                // Anda perlu cara untuk mengetahui apakah entitas sudah ada di DB (misal cek PK)
                // Ini bisa rumit untuk bulk, tapi kita akan asumsikan 'BulkInsertOrUpdateAsync' dari EFCore.BulkExtensions
                // yang akan menangani penentuan Add/Update berdasarkan PK.
                // Kita perlu mengisi audit fields sesuai kondisinya.

                // Jika ingin mengisi audit fields berdasarkan apakah itu insert atau update:
                // Opsi 1: Coba ambil dari DB dulu untuk setiap item (bisa lambat)
                // Opsi 2: Asumsikan default (misal, semua dianggap update kecuali PK 0/Guid.Empty)
                // Opsi 3 (paling umum untuk Bulk Upsert): Isi CreatedBy/Date jika PK 0/empty, else UpdatedBy/Date
                // Kita akan pakai opsi 3 untuk kesederhanaan.

                var tempEntity = entity; // Salin untuk passed by ref
                bool isNew = true; // Asumsi default, sesuaikan dengan cara cek PK Anda
                if (typeof(T).GetProperty("ID")?.GetValue(entity) is int intId && intId > 0) isNew = false;
                else if (typeof(T).GetProperty("Id")?.GetValue(entity) is Guid guidId && guidId != Guid.Empty) isNew = false;
                // Sesuaikan deteksi "isNew" dengan PK Anda

                if (isNew)
                {
                    await ValidateTenantAccess(tempEntity, isNewEntity: true);
                    SetAuditAndTenantFieldsOnAdd(ref tempEntity);
                }
                else
                {
                    await ValidateTenantAccess(tempEntity, isNewEntity: false);
                    SetAuditFieldsOnUpdate(ref tempEntity);
                }
            }

            // Metode ini memerlukan `IUnitOfWork` untuk eksposur `_context`
            // Anda perlu pastikan metode GetRepository<T>().BulkInsertOrUpdateAsync
            // menerima `CoreDbContext` atau `DbSet` sebagai parameter, atau `unitOfWork.Context`
            // memiliki method BulkInsertOrUpdateAsync yang di-extend oleh EFCore.BulkExtensions.
            await unitOfWork.GetRepository<T>().BulkInsertOrUpdateAsync(entityList);
        }

        public async Task BulkInsertOrUpdateAsync(IEnumerable<T> entities, IEnumerable<string> conflictColumns)
        {
            //using (var unitOfWork = _unitOfWorkFactory.Create(_connectionKey))
            //{
            //    await unitOfWork.GetRepository<T>().BulkInsertOrUpdateAsync(entities, conflictColumns);
            //    await unitOfWork.CommitAsync(true);
            //}

            var entityList = entities.ToList();
            foreach (var entity in entityList)
            {
                var tempEntity = entity;
                // Logika isNew untuk audit fields (sama seperti di atas)
                bool isNew = true; // Sesuaikan
                if (isNew) { await ValidateTenantAccess(tempEntity, isNewEntity: true); SetAuditAndTenantFieldsOnAdd(ref tempEntity); }
                else { await ValidateTenantAccess(tempEntity, isNewEntity: false); SetAuditFieldsOnUpdate(ref tempEntity); }
            }
            using (var unitOfWork = _unitOfWorkFactory.Create(_connectionKey))
            {
                await unitOfWork.GetRepository<T>().BulkInsertOrUpdateAsync(entityList, conflictColumns);
                await unitOfWork.CommitAsync(true);
            }
        }

        public async Task BulkInsertOrUpdateAsync(IUnitOfWork unitOfWork, IEnumerable<T> entities, IEnumerable<string> conflictColumns)
        {
            //await unitOfWork.GetRepository<T>().BulkInsertOrUpdateAsync(entities, conflictColumns);

            var entityList = entities.ToList();
            foreach (var entity in entityList)
            {
                var tempEntity = entity;
                // Logika isNew untuk audit fields (sama seperti di atas)
                bool isNew = true; // Sesuaikan
                if (isNew) { await ValidateTenantAccess(tempEntity, isNewEntity: true); SetAuditAndTenantFieldsOnAdd(ref tempEntity); }
                else { await ValidateTenantAccess(tempEntity, isNewEntity: false); SetAuditFieldsOnUpdate(ref tempEntity); }
            }

            await unitOfWork.GetRepository<T>().BulkInsertOrUpdateAsync(entityList, conflictColumns);
        }

        public async Task BulkSynchronizeAsync(IEnumerable<T> entities)
        {
            //using (var unitOfWork = _unitOfWorkFactory.Create(_connectionKey))
            //{
            //    await unitOfWork.GetRepository<T>().BulkSynchronizeAsync(entities);
            //    await unitOfWork.CommitAsync(true);
            //}

            var entityList = entities.ToList();
            // Untuk BulkSynchronize, Anda biasanya hanya perlu mengisi Created/Updated fields.
            // Validasi tenant access perlu dilakukan untuk semua entitas yang akan diinsert/update.
            // Entitas yang akan dihapus akan ditentukan oleh BulkExtensions, bukan di sini.
            foreach (var entity in entityList)
            {
                var tempEntity = entity;
                // Asumsi: Semua entitas yang diinput ke Synchronize akan di-insert/update.
                // Jika ingin membedakan Add/Update, perlu deteksi PK di sini juga.
                bool isNew = true; // Sesuaikan
                if (isNew) { await ValidateTenantAccess(tempEntity, isNewEntity: true); SetAuditAndTenantFieldsOnAdd(ref tempEntity); }
                else { await ValidateTenantAccess(tempEntity, isNewEntity: false); SetAuditFieldsOnUpdate(ref tempEntity); }
            }

            using (var unitOfWork = _unitOfWorkFactory.Create(_connectionKey))
            {
                await unitOfWork.GetRepository<T>().BulkSynchronizeAsync(entityList);
                await unitOfWork.CommitAsync(true);
            }
        }

        public async Task BulkSynchronizeAsync(IUnitOfWork unitOfWork, IEnumerable<T> entities)
        {
            //await unitOfWork.GetRepository<T>().BulkSynchronizeAsync(entities);
            var entityList = entities.ToList();
            // Untuk BulkSynchronize, Anda biasanya hanya perlu mengisi Created/Updated fields.
            // Validasi tenant access perlu dilakukan untuk semua entitas yang akan diinsert/update.
            // Entitas yang akan dihapus akan ditentukan oleh BulkExtensions, bukan di sini.
            foreach (var entity in entityList)
            {
                var tempEntity = entity;
                // Asumsi: Semua entitas yang diinput ke Synchronize akan di-insert/update.
                // Jika ingin membedakan Add/Update, perlu deteksi PK di sini juga.
                bool isNew = true; // Sesuaikan
                if (isNew) { await ValidateTenantAccess(tempEntity, isNewEntity: true); SetAuditAndTenantFieldsOnAdd(ref tempEntity); }
                else { await ValidateTenantAccess(tempEntity, isNewEntity: false); SetAuditFieldsOnUpdate(ref tempEntity); }
            }

            await unitOfWork.GetRepository<T>().BulkSynchronizeAsync(entityList);
        }

        public async Task BulkSynchronizeAsync(IEnumerable<T> entities, IEnumerable<string> conflictColumns)
        {
            //using (var unitOfWork = _unitOfWorkFactory.Create(_connectionKey))
            //{
            //    await unitOfWork.GetRepository<T>().BulkSynchronizeAsync(entities, conflictColumns);
            //    await unitOfWork.CommitAsync(true);
            //}

            var entityList = entities.ToList();
            foreach (var entity in entityList)
            {
                var tempEntity = entity;
                bool isNew = true; // Sesuaikan
                if (isNew) { await ValidateTenantAccess(tempEntity, isNewEntity: true); SetAuditAndTenantFieldsOnAdd(ref tempEntity); }
                else { await ValidateTenantAccess(tempEntity, isNewEntity: false); SetAuditFieldsOnUpdate(ref tempEntity); }
            }
            using (var unitOfWork = _unitOfWorkFactory.Create(_connectionKey))
            {
                await unitOfWork.GetRepository<T>().BulkSynchronizeAsync(entityList, conflictColumns);
                await unitOfWork.CommitAsync(true);
            }
        }

        public async Task BulkSynchronizeAsync(IUnitOfWork unitOfWork, IEnumerable<T> entities, IEnumerable<string> conflictColumns)
        {
            //await unitOfWork.GetRepository<T>().BulkSynchronizeAsync(entities, conflictColumns);
            var entityList = entities.ToList();
            foreach (var entity in entityList)
            {
                var tempEntity = entity;
                bool isNew = true; // Sesuaikan
                if (isNew) { await ValidateTenantAccess(tempEntity, isNewEntity: true); SetAuditAndTenantFieldsOnAdd(ref tempEntity); }
                else { await ValidateTenantAccess(tempEntity, isNewEntity: false); SetAuditFieldsOnUpdate(ref tempEntity); }
            }

            await unitOfWork.GetRepository<T>().BulkSynchronizeAsync(entityList, conflictColumns);
        }


        public async Task ExecuteStoredProcedureAsync(string procedureName, params SqlParameter[] parameters)
        {
            using (var unitOfWork = _unitOfWorkFactory.Create(_connectionKey))
            {
                await unitOfWork.GetRepository<T>().ExecuteStoredProcedureAsync(procedureName, parameters);
            }
        }
        public async Task<IEnumerable<T>> ExecuteStoredProcedureQueryAsync(string procedureName, params SqlParameter[] parameters)
        {
            using (var unitOfWork = _unitOfWorkFactory.Create(_connectionKey))
            {
                return await unitOfWork.GetRepository<T>().ExecuteStoredProcedureQueryAsync<T>(procedureName, parameters);
            }
        }

        public async Task<DataTablesResponse<T>> GetDataForDataTablesAsync<TRequest>(
                                                                                        TRequest request,
                                                                                        Func<TRequest, Expression<Func<T, bool>>?>? buildCustomFilter = null
                                                                                    ) where TRequest : DataTablesRequest
        {
            var response = new DataTablesResponse<T> { Draw = request.Draw };

            try
            {
                int pageSize = request.Length > 0 ? request.Length : 10;
                int pageIndex = (request.Start / pageSize) + 1;

                // Build filters
                Expression<Func<T, bool>>? dtFilter = DataTablesQueryAdapter<T>.BuildFilterExpression(request);
                Expression<Func<T, bool>>? customFilter = buildCustomFilter?.Invoke(request);
                Expression<Func<T, bool>>? finalFilter = CombineFiltersHelper(customFilter, dtFilter);

                // Build order by
                var finalOrderBy = DataTablesQueryAdapter<T>.BuildOrderByFunc(request);

                // Get total count
                response.RecordsTotal = await GetCountAsync(finalFilter);

                // Get paged data
                var pagedResult = await GetPagedAsync(pageIndex, pageSize, finalFilter, finalOrderBy);

                response.RecordsFiltered = pagedResult.TotalCount;
                response.Data = pagedResult.Items.ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error processing DataTables request: {ex}");
                response.Error = "Terjadi kesalahan saat memproses data.";
            }

            return response;
        }

        public async Task<List<T>> GetDataByFilterAsync<TRequest>(
            TRequest request,
            Func<TRequest, Expression<Func<T, bool>>?>? buildCustomFilter = null
        ) where TRequest : class 
        {
            using (var unitOfWork = _unitOfWorkFactory.Create(_connectionKey))
            {
                IQueryable<T> query = unitOfWork.GetRepository<T>().GetListQuery();

                query = AppendTenantFilter(query);

                Expression<Func<T, bool>>? customFilter = buildCustomFilter?.Invoke(request);

                if (customFilter != null)
                {
                    query = query.Where(customFilter);
                }

                return await query.ToListAsync();
            }
        }
        //public async Task<(List<T> Data, int Total, int Filtered)> ExecutePagedStoredProcedureAsync<T>(
        //                                                                                            string storedProcName,
        //                                                                                            //Action<DbParameterCollection> setParameters)
        //                                                                                            SqlParameter[] parameters)
        //                                                                                            where T : class, new()
        //{
        //    using var _context = _unitOfWorkFactory.Create(_connectionKey).Context;
        //    using var command = _context.Database.GetDbConnection().CreateCommand();
        //    command.CommandText = storedProcName;
        //    command.CommandType = CommandType.StoredProcedure;

        //    if (parameters != null)
        //    {
        //        foreach (var param in parameters)
        //        {
        //            command.Parameters.Add(param);
        //        }
        //    }

        //    if (command.Connection.State != ConnectionState.Open)
        //        await command.Connection.OpenAsync();

        //    var result = new List<T>();
        //    int totalCount = 0, filteredCount = 0;

        //    using (var reader = await command.ExecuteReaderAsync())
        //    {
        //        result = _context.MapToList<T>(reader).ToList(); // Mapping helper (lihat bawah)
        //    }

        //    totalCount = (int)((SqlParameter)command.Parameters["@TotalCount"]).Value;
        //    filteredCount = (int)((SqlParameter)command.Parameters["@FilteredCount"]).Value;

        //    return (result, totalCount, filteredCount);
        //}

        /// <summary>
        /// Executes a stored procedure that returns a list of data.
        /// </summary>
        /// <typeparam name="T">The type of objects to return in the list.</typeparam>
        /// <param name="storedProcedureName">The name of the stored procedure.</param>
        /// <param name="parameters">The parameters for the stored procedure (optional).</param>
        /// <param name="transaction">The database transaction (optional).</param>
        /// <param name="commandTimeout">The command timeout in seconds (optional).</param>
        /// <returns>An IEnumerable of T objects.</returns>
        public IEnumerable<T> ExecuteStoredProcedureQuery<T>(
            string storedProcedureName,
            object parameters = null,
            IDbTransaction transaction = null,
            int? commandTimeout = null)
        {
            IDbConnection connection = _unitOfWorkFactory.Create(_connectionKey).Context.Database.GetDbConnection();
            bool wasConnectionClosed = false;

            try
            {
                if (connection.State != ConnectionState.Open)
                {
                    connection.Open();
                    wasConnectionClosed = true; // Tandai bahwa koneksi dibuka oleh metode ini
                }

                // Eksekusi SP menggunakan Dapper
                return connection.Query<T>(
                    sql: storedProcedureName,
                    param: parameters,
                    commandType: CommandType.StoredProcedure,
                    transaction: transaction,
                    commandTimeout: commandTimeout
                );
            }
            finally
            {
                // Tutup koneksi hanya jika dibuka oleh metode ini
                if (wasConnectionClosed && connection.State == ConnectionState.Open)
                {
                    connection.Close();
                }
            }
        }

        public async Task<IEnumerable<dynamic>> ExecuteStoredProcedureQueryDynamic(
            string storedProcedureName,
            DynamicParameters parameters,
            IDbTransaction transaction = null,
            int? commandTimeout = null)
        {
            IDbConnection connection = _unitOfWorkFactory.Create(_connectionKey).Context.Database.GetDbConnection();
            bool wasConnectionClosed = false;

            try
            {
                if (connection.State != ConnectionState.Open)
                {
                    connection.Open();
                    wasConnectionClosed = true; // Tandai bahwa koneksi dibuka oleh metode ini
                }

                // Eksekusi SP menggunakan Dapper
                return connection.Query<T>(
                    sql: storedProcedureName,
                    param: parameters,
                    commandType: CommandType.StoredProcedure,
                    transaction: transaction,
                    commandTimeout: commandTimeout
                );
            }
            finally
            {
                // Tutup koneksi hanya jika dibuka oleh metode ini
                if (wasConnectionClosed && connection.State == ConnectionState.Open)
                {
                    connection.Close();
                }
            }
        }

        // Helper untuk menggabungkan filter (sama seperti di Adapter, bisa ditaruh di tempat terpusat)
        public Expression<Func<T, bool>>? CombineFiltersHelper(Expression<Func<T, bool>>? first, Expression<Func<T, bool>>? second)
        {
            if (first == null) return second;
            if (second == null) return first;

            var parameter = Expression.Parameter(typeof(T), "x");
            var visitor = new DataTablesQueryAdapter<T>.ParameterUpdateVisitor(second.Parameters.First(), parameter);
            var secondBody = visitor.Visit(second.Body);
            visitor = new DataTablesQueryAdapter<T>.ParameterUpdateVisitor(first.Parameters.First(), parameter);
            var firstBody = visitor.Visit(first.Body);

            var body = Expression.AndAlso(firstBody, secondBody);
            return Expression.Lambda<Func<T, bool>>(body, parameter);
        }





        #region "Helper Multi Company"

        // --- HELPER UNTUK MENAMBAHKAN FILTER TENANT SECARA MANUAL ---
        // Metode ini akan digunakan oleh semua operasi GET/FETCH di BaseService
        protected IQueryable<T> AppendTenantFilter(IQueryable<T> query)
        {
            if (typeof(ITenantAwareEntity).IsAssignableFrom(typeof(T)))
            {
                var currentCompanyGroupId = _applicationContext.CompanyGroupID;
                var currentCompanyId = _applicationContext.CompanyID;

                // Jika CompanyGroupID tidak ada di cookie, filter semua data untuk keamanan.
                if (!currentCompanyGroupId.HasValue)
                {
                    return query.Where(e => false);
                }

                // Filter berdasarkan MstCompanyGroupID
                query = query.Where(e => ((ITenantAwareEntity)(object)e!).MstCompanyGroupID == currentCompanyGroupId.Value);

                // Filter berdasarkan MstCompanyID
                if (currentCompanyId.HasValue)
                {
                    // User melihat data spesifik perusahaan (yang CompanyID-nya cocok) ATAU data tingkat grup (yang CompanyID-nya NULL)
                    query = query.Where(e => ((ITenantAwareEntity)(object)e!).MstCompanyID == currentCompanyId.Value || ((ITenantAwareEntity)(object)e!).MstCompanyID == null);
                }
                else
                {
                    // User hanya melihat data tingkat grup (karena CompanyID di cookie null)
                    query = query.Where(e => ((ITenantAwareEntity)(object)e!).MstCompanyID == null);
                }
            }
            return query;
        }

        // --- HELPER UNTUK MENGISI KOLOM AUDIT & TENANT ID SAAT MENAMBAH/MEMPERBARUI ---
        protected void SetAuditAndTenantFieldsOnAdd(ref T entity)
        {
            var currentUser = _applicationContext.User;
            var currentCompanyGroupId = _applicationContext.CompanyGroupID;

            if (entity is IAuditableEntity auditableEntity)
            {
                auditableEntity.CreatedDate = DateTime.Now;
                auditableEntity.CreatedBy = currentUser?.UserId ?? "System";
                auditableEntity.IsActive = true;
                // Updated fields can also be set here for initial creation if desired
                auditableEntity.UpdatedDate = null;
                auditableEntity.UpdatedBy = null;
            }

            if (entity is ITenantAwareEntity tenantAwareEntity)
            {
                // MstCompanyGroupID selalu dari cookie (via IApplicationContext)
                if (!currentCompanyGroupId.HasValue)
                {
                    throw new InvalidOperationException("Company Group context is missing. Cannot save tenant-aware entity.");
                }
                tenantAwareEntity.MstCompanyGroupID = currentCompanyGroupId.Value;

                // MstCompanyID: Diharapkan sudah ada di objek 'entity' dari Front End / Service spesifik.
                // Tidak diisi otomatis dari cookie di sini.
            }
        }

        protected void SetAuditFieldsOnUpdate(ref T entity)
        {
            var currentUser = _applicationContext.User;
            if (entity is IAuditableEntity auditableEntity)
            {
                auditableEntity.UpdatedDate = DateTime.Now;
                auditableEntity.UpdatedBy = currentUser?.UserId ?? "System";
                // CreatedDate dan CreatedBy tidak diubah saat update
            }
        }

        // --- VALIDASI KEAMANAN (PENTING!) ---
        // Metode ini akan dipanggil sebelum operasi ADD/UPDATE untuk memastikan user berhak
        protected async Task ValidateTenantAccess(T entity, bool isNewEntity)
        {
            var currentUser = _applicationContext.User;
            var currentCompanyGroupIdFromCookie = _applicationContext.CompanyGroupID;
            var currentCompanyGroupNameFromCookie = _applicationContext.CompanyGroupName;
            var currentCompanyIdFromCookie = _applicationContext.CompanyID;

            if (currentUser == null)
            {
                throw new UnauthorizedAccessException("User not authenticated.");
            }
            if (!currentCompanyGroupIdFromCookie.HasValue)
            {
                throw new UnauthorizedAccessException("Company Group context is missing from cookie.");
            }

            if (entity is ITenantAwareEntity tenantAwareEntity)
            {
                var entityCompanyGroupId = tenantAwareEntity.MstCompanyGroupID;
                var entityCompanyId = tenantAwareEntity.MstCompanyID;

                var companygroup = await _serviceProvider.GetRequiredService<ImstCompanyGroupService>().GetByPKAsync(entityCompanyGroupId);
                var company = await _serviceProvider.GetRequiredService<ImstCompanyService>().GetByPKAsync(entityCompanyId);

                if (!isNewEntity)
                {
                    // Pastikan CompanyGroupID di objek data sama dengan CompanyGroupID di cookie
                    if (entityCompanyGroupId != currentCompanyGroupIdFromCookie.Value)
                    {
                        throw new SecurityException($"Unauthorized attempt to save data for Company Group {companygroup.CompanyGroupName}. Current context is {currentCompanyGroupNameFromCookie}.");
                    }
                }

                // Panggil IUserAccessValidationService untuk validasi hak akses bisnis
                bool isAuthorized = await _applicationContext.IsUserAuthorizedForTenant((int)currentCompanyGroupIdFromCookie, entityCompanyId);
                if (!isAuthorized)
                {
                    throw new SecurityException($"User \"{currentUser.UserName} ({currentUser.UserId})\" not authorized for Company Group: {companygroup.CompanyGroupName} / Company: {company.CompanyName}.");
                }
            }
            // Jika entity tidak ITenantAwareEntity, tidak perlu validasi tenant di sini
        }
        #endregion
    }
}
