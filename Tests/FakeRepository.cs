using System.Collections.Generic;
using System.Linq;
using DeanOfficeSystem.DAL;

namespace DeanOfficeSystem.Tests
{
    public class FakeRepository<T> : IRepository<T> where T : class
    {
        private readonly List<T> _items = new List<T>();

        public void Add(T item) => _items.Add(item);

        public void Delete(T item) => _items.Remove(item);

        public List<T> GetAll() => _items;

        public T GetById(int id)
        {
            var prop = typeof(T).GetProperty("Id");
            if (prop == null) throw new System.InvalidOperationException("Type has no Id property");
            return _items.FirstOrDefault(i => {
                var v = prop.GetValue(i);
                return v != null && System.Convert.ToInt32(v) == id;
            })!;
        }

        public void Update(T item) { }
    }
}