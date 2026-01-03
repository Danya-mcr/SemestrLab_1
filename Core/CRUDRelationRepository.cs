using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using Dao;

namespace Core
{
    public class CRUDRelationRepository<T> : IRelation<T> where T : class
    {
        protected readonly DbSet<T> dbSet;
        public AbstractContext<T> context;
        public CRUDRelationRepository(AbstractContext<T> cntxt)
        {
            context = cntxt;
            dbSet = cntxt.Entities;
        }

        public List<T> ReadAllChild(long parentId) { 
            return dbSet.Where(obj => EF.Property<long>(obj, "ParentId") == parentId).ToList();
        }

        public T ReadRelation(long parentId, long childId)
        {
            return dbSet.Where(obj => EF.Property<long>(obj, "ParentId") == parentId && EF.Property<long>(obj, "ChildId") == childId).FirstOrDefault();
        }

        public T ReadParent(long childId)
        {
            return dbSet.Where(obj => EF.Property<long>(obj, "ChildId") == childId).FirstOrDefault();
        }
        public void Create(T obj)
        {
            dbSet.Add(obj);
            context.SaveChanges();
        }

        public void Delete(long parentId, long childId)
        {
            T obj = dbSet.FirstOrDefault(r => EF.Property<long>(r, "ParentId") == parentId && EF.Property<long>(r, "ChildId") == childId);
            dbSet.Remove(obj);
            context.SaveChanges();
        }
    }
}
