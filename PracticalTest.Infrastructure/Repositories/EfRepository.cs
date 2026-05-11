using Microsoft.EntityFrameworkCore;
using PracticalTest.Application.Abstractions.BaseRespository;
using PracticalTest.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace PracticalTest.Infrastructure.Repositories
{
    public class EfRepository<T> : IRepository<T> where T : class
    {
        private readonly ApplicationDbContext _db;
        public EfRepository(ApplicationDbContext db) => _db = db;

        public async Task<T?> GetByIdAsync(int id, CancellationToken ct = default)
            => await _db.Set<T>().FindAsync([id], ct);

        public async Task<IReadOnlyList<T>> ListAsync(Expression<Func<T, bool>>? predicate = null, CancellationToken ct = default)
        {
            IQueryable<T> q = _db.Set<T>().AsNoTracking();
            if (predicate != null) q = q.Where(predicate);
            return await q.ToListAsync(ct);
        }

        public async Task AddAsync(T entity, CancellationToken ct = default)
            => await _db.Set<T>().AddAsync(entity, ct);

        public void Update(T entity) => _db.Set<T>().Update(entity);
        public void Remove(T entity) => _db.Set<T>().Remove(entity);

        public Task<int> SaveChangesAsync(CancellationToken ct = default)
            => _db.SaveChangesAsync(ct);
    }
}
