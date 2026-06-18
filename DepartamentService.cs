using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace zad3_koscheev_var3
{
    public class DepartmentService
    {
        // 2 вида коллекций
        private List<Department> _list = new List<Department>();
        private Dictionary<int, Department> _dict = new Dictionary<int, Department>();

        // --- Получение данных ---
        public List<Department> GetAll() => new List<Department>(_list);
        public Dictionary<int, Department> GetDict() => new Dictionary<int, Department>(_dict);

        // --- Добавление (2 перегрузки) ---
        public void Add(Department d)
        {
            _list.Add(d);
            _dict[_list.Count] = d;
        }

        public void Add(int id, Department d)
        {
            if (_dict.ContainsKey(id))
                throw new ArgumentException($"ID {id} уже существует");
            _list.Add(d);
            _dict[id] = d;
        }

        // --- Удаление (2 перегрузки) ---
        public bool Remove(Department d)
        {
            if (!_list.Remove(d)) return false;

            var key = _dict.First(x => x.Value == d).Key;
            return _dict.Remove(key);
        }

        public bool Remove(int id)
        {
            if (!_dict.TryGetValue(id, out var d)) return false;
            _list.Remove(d);
            return _dict.Remove(id);
        }

        // --- LINQ методы ---

        // 1. Фильтр по качеству
        public List<Department> FilterByQuality(decimal min)
        {
            return _list.Where(d => d.CalculateQuality() > min).ToList();
        }

        // 2. Сортировка по качеству
        public List<Department> SortByQuality(bool desc = true)
        {
            return desc
                ? _list.OrderByDescending(d => d.CalculateQuality()).ToList()
                : _list.OrderBy(d => d.CalculateQuality()).ToList();
        }

        // 3. Фильтр по сотрудникам
        public List<Department> FilterByEmployees(int min, int max)
        {
            return _list.Where(d => d.EmployeeCount >= min && d.EmployeeCount <= max).ToList();
        }

        // 4. Максимальное качество
        public decimal MaxQuality() => _list.Any() ? _list.Max(d => d.CalculateQuality()) : 0;

        // 5. Среднее качество
        public decimal AvgQuality() => _list.Any() ? _list.Average(d => d.CalculateQuality()) : 0;

        // 6. Количество
        public int Count() => _list.Count;
    }
}
