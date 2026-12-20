using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace UchetTehniki
{
    /// <summary>
    /// Логика взаимодействия для RolesWindow.xaml
    /// </summary>
    public partial class RolesWindow : Window
    {
        UchetTehnikiEntities entities = new UchetTehnikiEntities();
        Users currentUser;

        public RolesWindow(Users u)
        {
            InitializeComponent();

            currentUser = u;
            UserLB.Text = "Пользователь: " + u.Last_name + " " + u.First_name + " (" + u.Roles.Name + ")";

            foreach (var role in entities.Roles)
                RolesList.Items.Add(role);

            CountZap.Text = "Всего ролей: " + entities.Roles.Count();
        }

        private void RolesList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            Roles selected = RolesList.SelectedItem as Roles;
            if (selected != null)
            {
                NameTB.Text = selected.Name;
                InfoTB.Text = "Пользователей с ролью: " + entities.Users.Count(x => x.Role_id == selected.Id);
            }
            else
            {
                NameTB.Text = "";
                InfoTB.Text = "Пользователей с ролью: 0";
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (NameTB.Text.Trim().Length < 3)
            {
                MessageBox.Show("Введите наименование роли (не менее 3 символов)!", "Сохранение",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            Roles role = RolesList.SelectedItem as Roles;
            bool novaya = (role == null);

            if (novaya)
            {
                role = new Roles();
                entities.Roles.Add(role);
                RolesList.Items.Add(role);
            }

            role.Name = NameTB.Text.Trim();
            entities.SaveChanges();
            RolesList.Items.Refresh();

            CountZap.Text = "Всего ролей: " + entities.Roles.Count();
            MessageBox.Show("Запись успешно сохранена!", "Сохранение",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            Roles delete = RolesList.SelectedItem as Roles;
            if (delete == null)
            {
                MessageBox.Show("Выберите роль для удаления!", "Удаление",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Проверка ссылочной целостности
            int svyaz = entities.Users.Count(x => x.Role_id == delete.Id);
            if (svyaz > 0)
            {
                MessageBox.Show("Удаление невозможно!\nС ролью связано пользователей: " + svyaz +
                    ".\nСначала переведите их на другую роль.", "Удаление",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            MessageBoxResult result = MessageBox.Show("Вы действительно хотите удалить роль «" +
                delete.Name.Trim() + "»?", "Удаление",
                MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result == MessageBoxResult.No)
                return;

            entities.Roles.Remove(delete);
            entities.SaveChanges();

            RolesList.Items.Remove(delete);
            RolesList.SelectedIndex = -1;
            CountZap.Text = "Всего ролей: " + entities.Roles.Count();
        }

        private void New_Click(object sender, RoutedEventArgs e)
        {
            RolesList.SelectedIndex = -1;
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
