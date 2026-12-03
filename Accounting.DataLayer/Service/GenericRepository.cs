using System;
using System.Data.Entity;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Data.Entity;

namespace Accounting.DataLayer.Service
{
    public class GenericRepository<TEntity> where TEntity : class
    {
        //برای اینکه بتوانیم از کار تکراری جلوگیری کنیم، به جای اینکه به ازای هر ریپازیتوری تمام کارهارا بسازیم
        // ی ریپازیتوری میسازیم که عملیاتی تکراری در این مینویسیم (مشترک ها را مینویسم
        //TEntity : برای نام باید بگیم نوع این ریپازیتوری از کدام جدوله
        //برای مثال :

        private Accounting_DBEntities _db;
        private DbSet<TEntity>_dbSet;

        public GenericRepository(Accounting_DBEntities db)
        {
            _db = db;
            _dbSet = _db.Set<TEntity>();
        }
        public virtual void Insert(TEntity entity)
        {
            _dbSet.Add(entity);
        }
        public virtual TEntity GetByID(object ID)
        {
            return _dbSet.Find(ID);
        }
        public virtual void Update(TEntity entity)
        {
            _dbSet.Attach(entity);
            _db.Entry(entity).State = EntityState.Modified;

        }
        public virtual void Delete (TEntity entity)
        {
            if (_db.Entry(entity).State == EntityState.Detached)
            {
                _dbSet.Attach(entity);
            }
            _dbSet.Remove(entity);
            
        }
        public virtual void Delete (object ID)
        {
            var entity = GetByID(ID);
            Delete(entity);
        }
        public virtual IEnumerable<TEntity> Get(Expression<Func<TEntity, bool>> where = null)
        {
            IQueryable<TEntity> query = _dbSet;

            if (where != null)
            {
                query = query.Where(where);
            }

            return query.ToList();
        }
        {

        }
    }
}
