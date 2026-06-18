using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace zad3_koscheev_var3
{
    public partial class MainWindow : Window
    {
        private DepartmentService _service = new DepartmentService();
        private Department _selected;

        public MainWindow()
        {
            InitializeComponent();

            // Показываем/скрываем панель вредности
            chkHazard.Checked += (s, e) => pnlHazard.Visibility = Visibility.Visible;
            chkHazard.Unchecked += (s, e) => pnlHazard.Visibility = Visibility.Collapsed;

            // Тестовые данные
            _service.Add(new Department("IT отдел", 50000, 30, 25, "Иванов"));
            _service.Add(new Department("HR отдел", 35000, 15, 10, "Петрова"));
            _service.Add(new DepartmentWithHazard("Производство", 40000, 25, 50, "Сидоров", 2));
            _service.Add(new DepartmentWithHazard("Лаборатория", 45000, 40, 15, "Смирнова", 3));
            _service.Add(new DepartmentWithHazard("Офис", 30000, 10, 30, "Козлов", 0));

            RefreshList();
        }

        private void RefreshList()
        {
            lstDepts.Items.Clear();
            foreach (var d in _service.GetAll())
                lstDepts.Items.Add(d);
            txtStatus.Text = $"Всего: {_service.Count()}";
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                decimal salary = decimal.Parse(txtSalary.Text);
                decimal coeff = decimal.Parse(txtCoeff.Text);
                int count = int.Parse(txtCount.Text);

                if (chkHazard.IsChecked == true)
                {
                    int hazard = int.Parse(txtHazard.Text);
                    _service.Add(new DepartmentWithHazard(txtName.Text, salary, coeff, count, txtHead.Text, hazard));
                }
                else
                {
                    _service.Add(new Department(txtName.Text, salary, coeff, count, txtHead.Text));
                }
                RefreshList();
                txtStatus.Text = "✓ Добавлено!";
            }
            catch (Exception ex)
            {
                txtStatus.Text = "Ошибка: " + ex.Message;
                MessageBox.Show(ex.Message, "Ошибка");
            }
        }

        private void BtnRemove_Click(object sender, RoutedEventArgs e)
        {
            if (_selected == null)
            {
                MessageBox.Show("Выберите отдел в списке");
                return;
            }
            _service.Remove(_selected);
            _selected = null;
            RefreshList();
            txtStatus.Text = "✓ Удалено!";
        }

        private void LstDepts_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (lstDepts.SelectedIndex >= 0)
            {
                var list = _service.GetAll();
                if (lstDepts.SelectedIndex < list.Count)
                    _selected = list[lstDepts.SelectedIndex];
            }
        }

        private void BtnInfo_Click(object sender, RoutedEventArgs e)
        {
            if (_selected != null)
                MessageBox.Show(_selected.GetInfo(), "Информация");
            else
                MessageBox.Show("Выберите отдел");
        }

        private void BtnRefresh_Click(object sender, RoutedEventArgs e)
        {
            RefreshList();
            txtStatus.Text = "Обновлено";
        }

        // --- LINQ методы ---

        private void BtnFilterQ_Click(object sender, RoutedEventArgs e)
        {
            var result = _service.FilterByQuality(5000000);
            ShowResult("Отделы с Q > 5 000 000", result);
        }

        private void BtnSort_Click(object sender, RoutedEventArgs e)
        {
            var result = _service.SortByQuality(true);
            ShowResult("Сортировка по Q (убывание)", result);
        }

        private void BtnFilterEmp_Click(object sender, RoutedEventArgs e)
        {
            var result = _service.FilterByEmployees(10, 50);
            ShowResult("Сотрудники от 10 до 50", result);
        }

        private void BtnMax_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show($"Максимальное Q: {_service.MaxQuality():F0}\n" +
                           $"Среднее Q: {_service.AvgQuality():F0}");
        }

        private void ShowResult(string title, System.Collections.Generic.List<Department> list)
        {
            if (list.Count == 0)
            {
                MessageBox.Show("Нет результатов");
                return;
            }

            string msg = title + $"\nНайдено: {list.Count}\n\n";
            foreach (var d in list)
                msg += d.ToString() + "\n";
            MessageBox.Show(msg, "Результаты LINQ");
        }
    }
}