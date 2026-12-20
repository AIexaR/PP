using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace UchetTehniki
{
    /// <summary>
    /// Логика взаимодействия для HistoryWindow.xaml
    /// </summary>
    public partial class HistoryWindow : Window
    {
        UchetTehnikiEntities entities = new UchetTehnikiEntities();
        Users currentUser;

        public HistoryWindow(Users u)
        {
            InitializeComponent();

            currentUser = u;
            UserLB.Text = "Пользователь: " + u.Last_name + " " + u.First_name + " (" + u.Roles.Name + ")";

            CB_User.Items.Add("Все пользователи");
            foreach (var user in entities.Users)
                CB_User.Items.Add(user);
            CB_User.SelectedIndex = 0;

            CB_Result.Items.Add("Все попытки");
            CB_Result.Items.Add("Только успешные");
            CB_Result.Items.Add("Только отказы");
            CB_Result.SelectedIndex = 0;

            UpdateData();
        }

        private void UpdateData()
        {
            var result = entities.VhodHistory.OrderByDescending(h => h.Vhod_date).ToList();

            if (CB_User.SelectedIndex > 0)
            {
                Users user = CB_User.SelectedItem as Users;
                result = result.Where(h => h.User_id == user.Id).ToList();
            }

            if (CB_Result.SelectedIndex == 1)
                result = result.Where(h => h.Success).ToList();
            if (CB_Result.SelectedIndex == 2)
                result = result.Where(h => !h.Success).ToList();

            HistoryGrid.ItemsSource = result;
            CountLB.Text = "Показано: " + result.Count + " из " + entities.VhodHistory.Count();
        }

        private void CB_User_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateData();
        }

        private void NazadBtn_Click(object sender, RoutedEventArgs e)
        {
            AdminWindow adminWindow = new AdminWindow(currentUser);
            this.Close();
            adminWindow.Show();
        }
    }
}
