using System.Collections.Generic;

namespace DAL.Interface
{
    public interface IRepo<T, TKey>
    {
        List<T> Get();
        T Get(TKey id);
        bool Create(T obj);
        bool Update(T obj);
        bool Delete(TKey id);
    }
}