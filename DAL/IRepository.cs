using System.Collections.Generic;

namespace DeanOfficeSystem.DAL
{
    public interface IRepository<T>
    {
        void Add(T item);
        void Delete(T item);
        void Update(T item);
        List<T> GetAll();
        T GetById(int id);
    }
}