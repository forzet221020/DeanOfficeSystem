using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace DeanOfficeSystem.DAL
{
    public class JsonRepository<T> : IRepository<T> where T : class
    {
        private readonly string _filePath;
        private List<T> _items;

        public JsonRepository(string fileName)
        {
            _filePath = fileName;
            if (!File.Exists(_filePath))
            {
                File.WriteAllText(_filePath, "[]");
            }
            _items = LoadData();
        }

        private List<T> LoadData()
        {
            string json = File.ReadAllText(_filePath);
            return JsonSerializer.Deserialize<List<T>>(json) ?? new List<T>();
        }

        private void SaveData()
        {
            string json = JsonSerializer.Serialize(_items);
            File.WriteAllText(_filePath, json);
        }

        public void Add(T item)
        {
            _items.Add(item);
            SaveData();
        }

        public void Delete(T item)
        {
            var props = typeof(T).GetProperty("Id");
            if (props == null) throw new System.InvalidOperationException("Type has no Id property");
            var idObj = props.GetValue(item);
            if (idObj == null) throw new System.InvalidOperationException("Id value is null");
            int idToDelete = System.Convert.ToInt32(idObj);

            var itemToRemove = _items.FirstOrDefault(i => {
                var v = props.GetValue(i);
                return v != null && System.Convert.ToInt32(v) == idToDelete;
            });
            if (itemToRemove != null)
            {
                _items.Remove(itemToRemove);
                SaveData();
            }
        }

        public void Update(T item)
        {
            var props = typeof(T).GetProperty("Id");
            if (props == null) throw new System.InvalidOperationException("Type has no Id property");
            var idObj = props.GetValue(item);
            if (idObj == null) throw new System.InvalidOperationException("Id value is null");
            int idToUpdate = System.Convert.ToInt32(idObj);

            var index = _items.FindIndex(i => {
                var v = props.GetValue(i);
                return v != null && System.Convert.ToInt32(v) == idToUpdate;
            });
            if (index != -1)
            {
                _items[index] = item;
                SaveData();
            }
        }

        public List<T> GetAll() => _items;

        public T GetById(int id)
        {
            var props = typeof(T).GetProperty("Id");
            if (props == null) throw new System.InvalidOperationException("Type has no Id property");
            return _items.FirstOrDefault(i => {
                var v = props.GetValue(i);
                return v != null && System.Convert.ToInt32(v) == id;
            })!;
        }
    }
}