using System.Data.Entity;

namespace Accounting.DataLayer.Service
{
    public class GenericRepository<TEntity> where TEntity : class
    {
        //برای اینکه بتوانیم از کار تکراری جلوگیری کنیم، به جای اینکه به ازای هر ریپازیتوری تمام کارهارا بسازیم
        // ی ریپازیتوری میسازیم که عملیاتی تکراری در این مینویسیم (مشترک ها را مینویسم
        //TEntity : برای نام باید بگیم نوع این ریپازیتوری از کدام جدوله
        //برای مثال : G

        private Accounting_DBEntities _db;
        private DbSet<TEntity> _dbSet;

        public GenericRepository(Accounting_DBEntities db)
        {
            _db = db;
            _dbSet = _db.Set<TEntity>();
        }

        // Insert
        public virtual void Insert(TEntity entity)
        {
            _dbSet.Add(entity);

        }

        //Get By ID
        public virtual TEntity GetByID(object id)
        {
            return _dbSet.Find(id);
        }
        //Update
        public virtual void Update(TEntity entity)
        {
            _dbSet.Attach(entity);
            _db.Entry(entity).State = EntityState.Modified;
        }

        //Delete
        public virtual void Delete(TEntity entity)
        {
            if (_db.Entry(entity).State == EntityState.Deleted)
            {
                _dbSet.Attach(entity);
            }
            _dbSet.Remove(entity);
        }

    }
}
