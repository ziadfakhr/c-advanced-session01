using System.Collections.Generic;

namespace GenericsAssignment
{
    public interface IRepository<T>
    {
        void Add(T item);
        List<T> GetAll();
    }
}
