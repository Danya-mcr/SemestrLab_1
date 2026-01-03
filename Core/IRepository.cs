namespace Core
{
    public interface IRepository<T>
    {
        abstract void Create(T obj);
        abstract List<T> ReadAll();
        abstract T ReadById(long id);
        abstract void Update(T obj);
        abstract void Delete(long id);
        abstract T ReadLast();
    }
}
