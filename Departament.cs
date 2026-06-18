using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace zad3_koscheev_var3
{
    public class Department
    {
        // Поля из задания
        public string Name { get; set; }
        public decimal BaseSalary { get; set; }
        public decimal Coefficient { get; set; }

        // Свои 2 поля
        public int EmployeeCount { get; set; }
        public string HeadName { get; set; }

        // Конструктор по умолчанию
        public Department()
        {
            Name = "Новый отдел";
            BaseSalary = 0;
            Coefficient = 0;
            EmployeeCount = 0;
            HeadName = "Не назначен";
        }

        // Конструктор с параметрами
        public Department(string name, decimal salary, decimal coeff, int count, string head)
        {
            Name = name;
            BaseSalary = salary;
            Coefficient = coeff;
            EmployeeCount = count;
            HeadName = head;
        }

        // Функция качества Q = оклад * (100 + коэффициент)
        public virtual decimal CalculateQuality()
        {
            return BaseSalary * (100 + Coefficient);
        }

        // Вывод информации
        public virtual string GetInfo()
        {
            return $"=== {Name} ===\n" +
                   $"Оклад: {BaseSalary:F2}\n" +
                   $"Коэф: {Coefficient}\n" +
                   $"Сотрудников: {EmployeeCount}\n" +
                   $"Руководитель: {HeadName}\n" +
                   $"Q = {CalculateQuality():F2}";
        }

        public override string ToString()
        {
            return $"{Name} (Q={CalculateQuality():F0})";
        }
    }
}