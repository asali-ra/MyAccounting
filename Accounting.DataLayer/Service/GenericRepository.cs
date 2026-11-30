using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Accounting.DataLayer.Service
{
    public class GenericRepository <TEntity> where TEntity : class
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
            _dbSet=_db.Set<TEntity>();
        }



    }
}
