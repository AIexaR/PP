using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace UchetTehniki
{
    /// <summary>
    /// Логика взаимодействия для KategoriyaWindow.xaml
    /// </summary>
    public partial class KategoriyaWindow : Window
    {
        UchetTehnikiEntities entities = new UchetTehnikiEntities();
        Users currentUser;

        public KategoriyaWindow(Users u)
        {
            InitializeComponent();

            currentUser = u;
            UserLB.Text = "Пользователь: " + u.Last_name + " " + u.First_name + " (" + u.Roles.Name + ")";

            foreach (var kat in entities.Kategoriya)
                KatList.Items.Add(kat);

            CountZap.Text = "Всего категорий: " + entities.Kategoriya.Count();
        }

        private void KatList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            Kategoriya selected = KatList.SelectedItem as Kategoriya;
            if (selected != null)
                NameTB.Text = selected.Name;
            else
                NameTB.Text = "";
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (NameTB.Text.Trim().Length < 2)
            {
                MessageBox.Show("Введите наименование категории (не менее 2 символов)!", "Сохранение",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            Kategoriya kategoriya = KatList.SelectedItem as Kategoriya;
            bool novaya = (kategoriya == null);

            if (novaya)
            {
                kategoriya = new Kategoriya();
                entities.Kategoriya.Add(kategoriya);
                KatList.Items.Add(kategoriya);
            }

            kategoriya.Name = NameTB.Text.Trim();
            entities.SaveChanges();
            KatList.Items.Refresh();

            CountZap.Text = "Всего категорий: " + entities.Kategoriya.Count();
            MessageBox.Show("Запись успешно сохранена!", "Сохранение",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            Kategoriya delete = KatList.SelectedItem as Kategoriya;
            if (delete == null)
            {
                MessageBox.Show("Выберите категорию для удаления!", "Удаление",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            MessageBoxResult result = MessageBox.Show("Вы действительно хотите удалить категорию «" +
                delete.Name.Trim() + "»?", "Удаление",
                MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result == MessageBoxResult.No)
                return;

            // Проверка ссылочной целостности
            int svyaz = entities.Tehnika.Count(t => t.Kategoriya_id == delete.Id);
            if (svyaz > 0)
            {
                MessageBox.Show("Удаление невозможно!\nК категории привязано единиц техники: " + svyaz +
                    ".\nСначала перенесите или удалите эту технику.", "Удаление",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            entities.Kategoriya.Remove(delete);
            entities.SaveChanges();

            KatList.Items.Remove(delete);
            KatList.SelectedIndex = -1;
            CountZap.Text = "Всего категорий: " + entities.Kategoriya.Count();
        }

        private void New_Click(object sender, RoutedEventArgs e)
        {
            KatList.SelectedIndex = -1;
            NameTB.Focus();
        }

        private void NazadBtn_Click(object sender, RoutedEventArgs e)
        {
            AdminWindow adminWindow = new AdminWindow(currentUser);
            this.Close();
            adminWindow.Show();
        }
    }
}
