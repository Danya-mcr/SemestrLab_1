using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core
{
    public interface IRelation<T>
    {
        abstract List<T> ReadAllChild(long parentId);
        abstract T ReadRelation(long parentId, long childId);
        abstract T ReadParent(long childId);
        abstract void Create(T obj);
        abstract void Delete(long parentId, long childId);
    }
}
