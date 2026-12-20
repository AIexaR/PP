using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace UchetTehniki
{
    /// <summary>
    /// Логика взаимодействия для UserWindow.xaml
    /// </summary>
    public partial class UserWindow : Window
    {
        UchetTehnikiEntities entities = new UchetTehnikiEntities();
        Users currentUser;

        public UserWindow(Users u)
        {
            InitializeComponent();

            currentUser = u;
            UserLB.Text = "Пользователь: " + u.Last_name + " " + u.First_name + " (" + u.Roles.Name + ")";

            CB_Kat.Items.Add("Все категории");
            foreach (var kat in entities.Kategoriya)
                CB_Kat.Items.Add(kat);
            CB_Kat.SelectedIndex = 0;

            CB_Kab.Items.Add("Все кабинеты");
            foreach (var kab in entities.Kabinet)
                CB_Kab.Items.Add(kab);
            CB_Kab.SelectedIndex = 0;

            CB_Sort.Items.Add("Без сортировки");
            CB_Sort.Items.Add("Наименование (А–Я)");
            CB_Sort.Items.Add("Наименование (Я–А)");
            CB_Sort.Items.Add("Цена по возрастанию");
            CB_Sort.Items.Add("Цена по убыванию");
            CB_Sort.Items.Add("Дата поступления (сначала новые)");
            CB_Sort.SelectedIndex = 0;

            UpdateData();
        }

        private void UpdateData()
        {
            var result = entities.Tehnika.ToList();

            // Поиск по двум критериям: наименование и инвентарный номер
            string poiskName = PoiskNameTB.Text.Trim().ToLower();
            string poiskInv = PoiskInvTB.Text.Trim().ToLower();

            if (poiskName != "")
                result = result.Where(t => t.Name.ToLower().Contains(poiskName) ||
                                           t.Kategoriya.Name.ToLower().Contains(poiskName)).ToList();

            if (poiskInv != "")
                result = result.Where(t => t.Inventory_number.ToLower().Contains(poiskInv)).ToList();

            // Фильтрация по категории
            if (CB_Kat.SelectedIndex > 0)
            {
                Kategoriya kat = CB_Kat.SelectedItem as Kategoriya;
                result = result.Where(t => t.Kategoriya_id == kat.Id).ToList();
            }

            // Фильтрация по кабинету
            if (CB_Kab.SelectedIndex > 0)
            {
                Kabinet kab = CB_Kab.SelectedItem as Kabinet;
                result = result.Where(t => t.Kabinet_id == kab.Id).ToList();
            }

            // Сортировка
            if (CB_Sort.SelectedIndex == 1)
                result = result.OrderBy(t => t.Name).ToList();
            if (CB_Sort.SelectedIndex == 2)
                result = result.OrderByDescending(t => t.Name).ToList();
            if (CB_Sort.SelectedIndex == 3)
                result = result.OrderBy(t => t.Price).ToList();
            if (CB_Sort.SelectedIndex == 4)
                result = result.OrderByDescending(t => t.Price).ToList();
            if (CB_Sort.SelectedIndex == 5)
                result = result.OrderByDescending(t => t.Date_postupleniya).ToList();

            LV.ItemsSource = result;

            // Счётчики записей
            int vsego = entities.Tehnika.Count();
            CountZap.Text = "Всего записей: " + vsego;
            FoundZap.Text = "Показано: " + result.Count;

            // Сообщение об отсутствии результатов поиска
            if (result.Count == 0)
                EmptyTB.Visibility = Visibility.Visible;
            else
                EmptyTB.Visibility = Visibility.Collapsed;
        }

        private void Poisk_TextChanged(object sender, TextChangedEventArgs e)
        {
            UpdateData();
        }

        private void CB_Filters_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateData();
        }

        private void Exit_Click(object sender, RoutedEventArgs e)
        {
            MainWindow mainWindow = new MainWindow();
            this.Close();
            mainWindow.Show();
        }
    }
}
