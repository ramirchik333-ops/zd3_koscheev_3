using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace zad3_koscheev_var3
{
    public class DepartmentWithHazard : Department
    {
        // Дополнительное поле P - вредность (0-3)
        private int _hazardLevel;
        public int HazardLevel
        {
            get => _hazardLevel;
            set
            {
                if (value < 0 || value > 3)
                    throw new ArgumentException("Вредность должна быть от 0 до 3");
                _hazardLevel = value;
            }
        }

        // Дополнительные свойства
        public string HazardCategory { get; private set; }
        public bool HasCompensation { get; private set; }

        public DepartmentWithHazard(string name, decimal salary, decimal coeff, int count, string head, int hazard)
            : base(name, salary, coeff, count, head)
        {
            HazardLevel = hazard;
            UpdateCategory();
        }

        private void UpdateCategory()
        {
            switch (HazardLevel)
            {
                case 0: HazardCategory = "Без вредности"; HasCompensation = false; break;
                case 1: HazardCategory = "Низкая"; HasCompensation = false; break;
                case 2: HazardCategory = "Средняя"; HasCompensation = true; break;
                case 3: HazardCategory = "Высокая"; HasCompensation = true; break;
            }
        }

        // Функция качества Qp = Q + Q/P (перекрывает базовую)
        public override decimal CalculateQuality()
        {
            decimal q = base.CalculateQuality();
            return HazardLevel == 0 ? q : q + q / HazardLevel;
        }

        public override string GetInfo()
        {
            return base.GetInfo() +
                   $"\nВредность: {HazardLevel} ({HazardCategory})" +
                   $"\nКомпенсация: {(HasCompensation ? "Да" : "Нет")}" +
                   $"\nQp = {CalculateQuality():F2}";
        }

        public override string ToString()
        {
            return $"{Name} (Qp={CalculateQuality():F0}, вред.{HazardLevel})";
        }
    }
}
