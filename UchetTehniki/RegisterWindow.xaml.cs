using System.Linq;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;

namespace UchetTehniki
{
    /// <summary>
    /// Логика взаимодействия для RegisterWindow.xaml
    /// </summary>
    public partial class RegisterWindow : Window
    {
        UchetTehnikiEntities entities = new UchetTehnikiEntities();

        public RegisterWindow()
        {
            InitializeComponent();

            // Роль «Администратор» при самостоятельной регистрации не выдаётся
            foreach (var role in entities.Roles)
                if (role.Name != "Администратор")
                    RoleCB.Items.Add(role);
        }

        private void RegSave_Click(object sender, RoutedEventArgs e)
        {
            string fam = FamTB.Text.Trim();
            string name = NameTB.Text.Trim();
            string otch = OtchTB.Text.Trim();
            string login = LoginTB.Text.Trim();
            string password = PassPB.Password;

            // Проверка заполненности полей
            if (fam == "" || name == "" || login == "" || password == "")
            {
                MessageBox.Show("Заполните фамилию, имя, логин и пароль!", "Регистрация",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            // Ограничения предметной области: ФИО только кириллицей
            Regex regexFIO = new Regex(@"^[А-Яа-яЁё\-]{2,}$");
            if (!regexFIO.IsMatch(fam) || !regexFIO.IsMatch(name) ||
                (otch != "" && !regexFIO.IsMatch(otch)))
            {
                MessageBox.Show("Фамилия, имя и отчество должны содержать только буквы кириллицы (не менее 2)!",
                    "Регистрация", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            // Логин: латиница, цифры, знак подчёркивания
            Regex regexLogin = new Regex(@"^[a-zA-Z0-9_]{4,20}$");
            if (!regexLogin.IsMatch(login))
            {
                MessageBox.Show("Логин должен содержать от 4 до 20 символов: латинские буквы, цифры, знак подчёркивания!",
                    "Регистрация", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            // Уникальность логина
            Users exist = entities.Users.FirstOrDefault(u => u.Login == login);
            if (exist != null)
            {
                MessageBox.Show("Пользователь с таким логином уже существует!", "Регистрация",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            // Пароль: не менее 6 символов
            if (password.Length < 6)
            {
                MessageBox.Show("Пароль должен содержать не менее 6 символов!", "Регистрация",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            // Пароли совпадают
            if (password != Pass2PB.Password)
            {
                MessageBox.Show("Пароли не совпадают!", "Регистрация",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (RoleCB.SelectedIndex == -1)
            {
                MessageBox.Show("Выберите роль!", "Регистрация",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            Users user = new Users();
            user.Last_name = fam;
            user.First_name = name;
            user.Middle_name = otch;
            user.Login = login;
            user.Password = password;
            user.Roles = RoleCB.SelectedItem as Roles;
            user.Is_blocked = false;
            entities.Users.Add(user);
            entities.SaveChanges();

            MessageBox.Show("Регистрация прошла успешно! Теперь войдите под своей учётной записью.",
                "Регистрация", MessageBoxButton.OK, MessageBoxImage.Information);
            this.Close();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
