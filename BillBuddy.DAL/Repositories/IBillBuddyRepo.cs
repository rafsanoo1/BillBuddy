using System;
using System.Collections.Generic;
using System.Text;
using System.Linq.Expressions;

namespace BillBuddy.DAL.Repositories
{
    public interface IBillBuddyRepo<T> where T : class
    {
        List<T> GetAll();
        T? GetById(int id);
        List<T> Find(Expression<Func<T, bool>> predicate);
        void Add(T entity);
        void Update(T entity);
        void Delete(T entity);
        void Save();
    }
}
