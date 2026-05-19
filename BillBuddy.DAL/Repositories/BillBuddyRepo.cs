using System;
using System.Collections.Generic;
using System.Text;
using BillBuddy.DAL.EF;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace BillBuddy.DAL.Repositories
{
    public class BillBuddyRepo<T> : IBillBuddyRepo<T> where T : class
    {
        private readonly BillBuddyDbContext _context;
        private readonly DbSet<T> _dbSet;

        public BillBuddyRepo(BillBuddyDbContext context)
        {
            _context = context;
            _dbSet = _context.Set<T>();
        }

        public List<T> GetAll()
        {
            return _dbSet.ToList();
        }

        public T? GetById(int id)
        {
            return _dbSet.Find(id);
        }

        public List<T> Find(Expression<Func<T, bool>> predicate)
        {
            return _dbSet.Where(predicate).ToList();
        }

        public void Add(T entity)
        {
            _dbSet.Add(entity);
        }

        public void Update(T entity)
        {
            _dbSet.Update(entity);
        }

        public void Delete(T entity)
        {
            _dbSet.Remove(entity);
        }

        public void Save()
        {
            _context.SaveChanges();
        }
    }
}
