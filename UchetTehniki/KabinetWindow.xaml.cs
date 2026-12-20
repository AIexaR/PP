using System.Linq;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;

namespace UchetTehniki
{
    /// <summary>
    /// Логика взаимодействия для KabinetWindow.xaml
    /// </summary>
    public partial class KabinetWindow : Window
    {
        UchetTehnikiEntities entities = new UchetTehnikiEntities();
        Users currentUser;

        public KabinetWindow(Users u)
        {
            InitializeComponent();

            currentUser = u;
            UserLB.Text = "Пользователь: " + u.Last_name + " " + u.First_name + " (" + u.Roles.Name + ")";

            foreach (var kab in entities.Kabinet)
                KabList.Items.Add(kab);

            CountZap.Text = "Всего кабинетов: " + entities.Kabinet.Count();
        }

        private void KabList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            Kabinet selected = KabList.SelectedItem as Kabinet;
            if (selected != null)
            {
                NomerTB.Text = selected.Nomer;
                NameTB.Text = selected.Name;
                OtvetstTB.Text = selected.Otvetstvennyi;
            }
            else
            {
                NomerTB.Text = "";
                NameTB.Text = "";
                OtvetstTB.Text = "";
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            // Ограничения предметной области
            if (!Regex.IsMatch(NomerTB.Text.Trim(), @"^[0-9А-Яа-яA-Za-z]{1,5}$"))
            {
                MessageBox.Show("Номер кабинета — от 1 до 5 символов (цифры или буквы)!", "Сохранение",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            if (NameTB.Text.Trim().Length < 3)
            {
                MessageBox.Show("Введите назначение кабинета (не менее 3 символов)!", "Сохранение",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            if (OtvetstTB.Text.Trim() != "" && !Regex.IsMatch(OtvetstTB.Text.Trim(), @"^[А-Яа-яЁё\s\.\-]{2,}$"))
            {
                MessageBox.Show("ФИО ответственного должно содержать только буквы кириллицы!", "Сохранение",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            Kabinet kabinet = KabList.SelectedItem as Kabinet;
            bool novyi = (kabinet == null);

            if (novyi)
            {
                kabinet = new Kabinet();
                entities.Kabinet.Add(kabinet);
                KabList.Items.Add(kabinet);
            }

            kabinet.Nomer = NomerTB.Text.Trim();
            kabinet.Name = NameTB.Text.Trim();
            kabinet.Otvetstvennyi = OtvetstTB.Text.Trim();
            entities.SaveChanges();
            KabList.Items.Refresh();

            CountZap.Text = "Всего кабинетов: " + entities.Kabinet.Count();
            MessageBox.Show("Запись успешно сохранена!", "Сохранение",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            Kabinet delete = KabList.SelectedItem as Kabinet;
            if (delete == null)
            {
                MessageBox.Show("Выберите кабинет для удаления!", "Удаление",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            MessageBoxResult result = MessageBox.Show("Вы действительно хотите удалить кабинет " +
                delete.Nomer + "?", "Удаление",
                MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result == MessageBoxResult.No)
                return;

            // Проверка ссылочной целостности
            int svyaz = entities.Tehnika.Count(t => t.Kabinet_id == delete.Id);
            if (svyaz > 0)
            {
                MessageBox.Show("Удаление невозможно!\nЗа кабинетом закреплено единиц техники: " + svyaz +
                    ".\nСначала перенесите или удалите эту технику.", "Удаление",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            entities.Kabinet.Remove(delete);
            entities.SaveChanges();

            KabList.Items.Remove(delete);
            KabList.SelectedIndex = -1;
            CountZap.Text = "Всего кабинетов: " + entities.Kabinet.Count();
        }

        private void New_Click(object sender, RoutedEventArgs e)
        {
            KabList.SelectedIndex = -1;
            NomerTB.Focus();
        }

        private void NazadBtn_Click(object sender, RoutedEventArgs e)
        {
            AdminWindow adminWindow = new AdminWindow(currentUser);
            this.Close();
            adminWindow.Show();
        }
    }
}
