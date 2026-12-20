using System;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace UchetTehniki
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        UchetTehnikiEntities entities = new UchetTehnikiEntities();
        Random rnd = new Random();
        string captchaCode = "";
        int failsCount = 0;
        int blockSeconds = 0;
        DispatcherTimer blockTimer = new DispatcherTimer();

        public MainWindow()
        {
            InitializeComponent();
            GenerateCaptcha();
            blockTimer.Interval = TimeSpan.FromSeconds(1);
            blockTimer.Tick += BlockTimer_Tick;
        }

        // Генерация капчи с графическим шумом
        private void GenerateCaptcha()
        {
            const string chars = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";
            captchaCode = "";
            CaptchaCanvas.Children.Clear();

            for (int i = 0; i < 4; i++)
            {
                char c = chars[rnd.Next(chars.Length)];
                captchaCode += c;

                TextBlock tb = new TextBlock();
                tb.Text = c.ToString();
                tb.FontSize = rnd.Next(22, 30);
                tb.FontWeight = FontWeights.Bold;
                tb.Foreground = new SolidColorBrush(Color.FromRgb((byte)rnd.Next(0, 120), (byte)rnd.Next(0, 120), (byte)rnd.Next(0, 120)));
                tb.RenderTransform = new RotateTransform(rnd.Next(-25, 26));
                Canvas.SetLeft(tb, 10 + i * 29 + rnd.Next(-3, 4));
                Canvas.SetTop(tb, rnd.Next(2, 12));
                CaptchaCanvas.Children.Add(tb);
            }

            // Шум: точки
            for (int i = 0; i < 45; i++)
            {
                Ellipse dot = new Ellipse();
                dot.Width = 2;
                dot.Height = 2;
                dot.Fill = new SolidColorBrush(Color.FromRgb((byte)rnd.Next(120, 220), (byte)rnd.Next(120, 220), (byte)rnd.Next(120, 220)));
                Canvas.SetLeft(dot, rnd.Next(0, 128));
                Canvas.SetTop(dot, rnd.Next(0, 46));
                CaptchaCanvas.Children.Add(dot);
            }

            // Шум: линии
            for (int i = 0; i < 6; i++)
            {
                Line line = new Line();
                line.X1 = rnd.Next(0, 130);
                line.Y1 = rnd.Next(0, 48);
                line.X2 = rnd.Next(0, 130);
                line.Y2 = rnd.Next(0, 48);
                line.Stroke = new SolidColorBrush(Color.FromRgb((byte)rnd.Next(100, 200), (byte)rnd.Next(100, 200), (byte)rnd.Next(100, 200)));
                line.StrokeThickness = 1;
                CaptchaCanvas.Children.Add(line);
            }
        }

        // Запись попытки входа в историю
        private void ZapVhod(string login, int? userId, bool success)
        {
            VhodHistory h = new VhodHistory();
            h.Login = login;
            h.User_id = userId;
            h.Vhod_date = DateTime.Now;
            h.Success = success;
            entities.VhodHistory.Add(h);
            entities.SaveChanges();
        }

        // Обработка неудачной попытки входа
        private void Neudacha(string message)
        {
            failsCount++;
            CaptchaPanel.Visibility = Visibility.Visible;
            CaptchaTB.Text = "";
            GenerateCaptcha();

            if (failsCount >= 3)
            {
                MessageBox.Show(message + "\n\nПревышено число попыток! Форма заблокирована на 30 секунд.",
                    "Авторизация", MessageBoxButton.OK, MessageBoxImage.Warning);
                StartBlock();
            }
            else
            {
                MessageBox.Show(message + "\nОсталось попыток: " + (3 - failsCount),
                    "Авторизация", MessageBoxButton.OK, MessageBoxImage.Error);
                StatusTB.Text = "Неверных попыток входа: " + failsCount + " из 3";
            }
        }

        // Блокировка формы после трёх неудачных попыток
        private void StartBlock()
        {
            blockSeconds = 30;
            VhodBtn.IsEnabled = false;
            RegisterBtn.IsEnabled = false;
            LoginTB.IsEnabled = false;
            PasswordPB.IsEnabled = false;
            CaptchaTB.IsEnabled = false;
            StatusTB.Text = "Блокировка: 30 сек.";
            blockTimer.Start();
        }

        private void BlockTimer_Tick(object sender, EventArgs e)
        {
            blockSeconds--;
            if (blockSeconds <= 0)
            {
                blockTimer.Stop();
                failsCount = 0;
                StatusTB.Text = "";
                VhodBtn.IsEnabled = true;
                RegisterBtn.IsEnabled = true;
                LoginTB.IsEnabled = true;
                PasswordPB.IsEnabled = true;
                CaptchaTB.IsEnabled = true;
                LoginTB.Text = "";
                PasswordPB.Password = "";
                CaptchaTB.Text = "";
                GenerateCaptcha();
                MessageBox.Show("Блокировка снята. Попробуйте войти снова.",
                    "Авторизация", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
                StatusTB.Text = "Блокировка: " + blockSeconds + " сек.";
        }

        private void Vhod_Click(object sender, RoutedEventArgs e)
        {
            string login = LoginTB.Text.Trim();
            string password = PasswordPB.Password;

            if (login == "" || password == "")
            {
                MessageBox.Show("Заполните логин и пароль!", "Авторизация",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            // Проверка капчи после первой неудачной попытки
            if (CaptchaPanel.Visibility == Visibility.Visible)
            {
                if (CaptchaTB.Text.Trim().ToUpper() != captchaCode)
                {
                    MessageBox.Show("Неверно введён код с картинки!", "Авторизация",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    CaptchaTB.Text = "";
                    GenerateCaptcha();
                    return;
                }
            }

            Users user = entities.Users.FirstOrDefault(u => u.Login == login);

            if (user == null)
            {
                ZapVhod(login, null, false);
                Neudacha("Пользователь с таким логином не найден!");
                return;
            }

            if (user.Password != password)
            {
                ZapVhod(login, user.Id, false);
                Neudacha("Неверный пароль!");
                return;
            }

            if (user.Is_blocked)
            {
                ZapVhod(login, user.Id, false);
                MessageBox.Show("Учётная запись заблокирована администратором!", "Авторизация",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            // Успешный вход
            ZapVhod(login, user.Id, true);
            MessageBox.Show("Вы вошли как " + user.Last_name + " " + user.First_name + " (" + user.Roles.Name + ")",
                "Авторизация", MessageBoxButton.OK, MessageBoxImage.Information);

            if (user.Roles.Name == "Администратор")
            {
                AdminWindow adminWindow = new AdminWindow(user);
                this.Close();
                adminWindow.Show();
            }
            else
            {
                UserWindow userWindow = new UserWindow(user);
                this.Close();
                userWindow.Show();
            }
        }

        private void RegisterBtn_Click(object sender, RoutedEventArgs e)
        {
            RegisterWindow registerWindow = new RegisterWindow();
            registerWindow.Owner = this;
            registerWindow.ShowDialog();
        }

        private void CaptchaRefresh_Click(object sender, RoutedEventArgs e)
        {
            GenerateCaptcha();
        }
    }
}
