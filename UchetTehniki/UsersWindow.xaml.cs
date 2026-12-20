using System.Linq;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;

namespace UchetTehniki
{
    /// <summary>
    /// Логика взаимодействия для UsersWindow.xaml
    /// </summary>
    public partial class UsersWindow : Window
    {
        UchetTehnikiEntities entities = new UchetTehnikiEntities();
        Users currentUser;

        public UsersWindow(Users u)
        {
            InitializeComponent();

            currentUser = u;
            UserLB.Text = "Пользователь: " + u.Last_name + " " + u.First_name + " (" + u.Roles.Name + ")";

            foreach (var user in entities.Users)
                UsersList.Items.Add(user);

            foreach (var role in entities.Roles)
                RoleCB.Items.Add(role);

            CountZap.Text = "Всего пользователей: " + entities.Users.Count();
        }

        private void UsersList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            Users selected = UsersList.SelectedItem as Users;

            if (selected != null)
            {
                FamTB.Text = selected.Last_name;
                NameTB.Text = selected.First_name;
                OtchTB.Text = selected.Middle_name;
                LoginTB.Text = selected.Login;
                PassTB.Text = selected.Password;
                RoleCB.SelectedItem = selected.Roles;
                BlockChB.IsChecked = selected.Is_blocked;
            }
            else
            {
                FamTB.Text = "";
                NameTB.Text = "";
                OtchTB.Text = "";
                LoginTB.Text = "";
                PassTB.Text = "";
                RoleCB.SelectedIndex = -1;
                BlockChB.IsChecked = false;
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            Users user = UsersList.SelectedItem as Users;
            bool novyi = (user == null);

            // --- Ограничения на ввод данных ---
            Regex regexFIO = new Regex(@"^[А-Яа-яЁё\-]{2,}$");
            if (!regexFIO.IsMatch(FamTB.Text.Trim()) || !regexFIO.IsMatch(NameTB.Text.Trim()) ||
                (OtchTB.Text.Trim() != "" && !regexFIO.IsMatch(OtchTB.Text.Trim())))
            {
                MessageBox.Show("Фамилия и имя должны содержать только буквы кириллицы (не менее 2)!", "Сохранение",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            string login = LoginTB.Text.Trim();
            Regex regexLogin = new Regex(@"^[a-zA-Z0-9_]{4,20}$");
            if (!regexLogin.IsMatch(login))
            {
                MessageBox.Show("Логин: от 4 до 20 символов — латинские буквы, цифры, знак подчёркивания!",
                    "Сохранение", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            int dubl;
            if (novyi)
                dubl = entities.Users.Count(x => x.Login == login);
            else
                dubl = entities.Users.Count(x => x.Login == login && x.Id != user.Id);
            if (dubl > 0)
            {
                MessageBox.Show("Пользователь с таким логином уже существует!", "Сохранение",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (PassTB.Text.Length < 6)
            {
                MessageBox.Show("Пароль должен содержать не менее 6 символов!", "Сохранение",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (RoleCB.SelectedIndex == -1)
            {
                MessageBox.Show("Выберите роль пользователя!", "Сохранение",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (novyi)
            {
                user = new Users();
                entities.Users.Add(user);
                UsersList.Items.Add(user);
            }

            user.Last_name = FamTB.Text.Trim();
            user.First_name = NameTB.Text.Trim();
            user.Middle_name = OtchTB.Text.Trim();
            user.Login = login;
            user.Password = PassTB.Text;
            user.Roles = RoleCB.SelectedItem as Roles;
            user.Is_blocked = BlockChB.IsChecked == true;

            entities.SaveChanges();
            UsersList.Items.Refresh();

            CountZap.Text = "Всего пользователей: " + entities.Users.Count();
            MessageBox.Show("Запись успешно сохранена!", "Сохранение",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            Users delete = UsersList.SelectedItem as Users;
            if (delete == null)
            {
                MessageBox.Show("Выберите пользователя для удаления!", "Удаление",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (delete.Id == currentUser.Id)
            {
                MessageBox.Show("Нельзя удалить собственную учётную запись!", "Удаление",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            MessageBoxResult result = MessageBox.Show("Вы действительно хотите удалить пользователя " +
                delete.Last_name + " " + delete.First_name + "?", "Удаление",
                MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result == MessageBoxResult.No)
                return;

            // Проверка ссылочной целостности: история входов
            int istoriya = entities.VhodHistory.Count(h => h.User_id == delete.Id);
            if (istoriya > 0)
            {
                MessageBoxResult otvet = MessageBox.Show("У пользователя есть история входов (" + istoriya +
                    " записей).\nУдалить пользователя вместе с историей?", "Удаление",
                    MessageBoxButton.YesNo, MessageBoxImage.Question);
                if (otvet == MessageBoxResult.No)
                    return;

                var zapisi = entities.VhodHistory.Where(h => h.User_id == delete.Id).ToList();
                entities.VhodHistory.RemoveRange(zapisi);
            }

            entities.Users.Remove(delete);
            entities.SaveChanges();

            UsersList.Items.Remove(delete);
            UsersList.SelectedIndex = -1;
            CountZap.Text = "Всего пользователей: " + entities.Users.Count();
            MessageBox.Show("Пользователь удалён.", "Удаление",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void New_Click(object sender, RoutedEventArgs e)
        {
            UsersList.SelectedIndex = -1;
            FamTB.Focus();
        }

        private void RoleCB_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
        }

        private void NazadBtn_Click(object sender, RoutedEventArgs e)
        {
            AdminWindow adminWindow = new AdminWindow(currentUser);
            this.Close();
            adminWindow.Show();
        }
    }
}
