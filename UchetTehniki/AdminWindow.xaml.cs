using System;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;

namespace UchetTehniki
{
    /// <summary>
    /// Логика взаимодействия для AdminWindow.xaml
    /// </summary>
    public partial class AdminWindow : Window
    {
        UchetTehnikiEntities entities = new UchetTehnikiEntities();
        Users currentUser;

        public AdminWindow(Users u)
        {
            InitializeComponent();

            currentUser = u;
            UserLB.Text = "Пользователь: " + u.Last_name + " " + u.First_name + " (" + u.Roles.Name + ")";

            foreach (var t in entities.Tehnika)
                TehList.Items.Add(t);

            foreach (var kat in entities.Kategoriya)
                CB_Kat.Items.Add(kat);
            foreach (var kab in entities.Kabinet)
                CB_Kab.Items.Add(kab);

            SostCB.Items.Add("Исправна");
            SostCB.Items.Add("Требует ремонта");
            SostCB.Items.Add("В ремонте");
            SostCB.Items.Add("Списана");
        }

        private void ShowPhoto(string path)
        {
            im.Source = null;
            if (string.IsNullOrWhiteSpace(path))
                return;
            try
            {
                string full = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, path.Trim().Replace('/', '\\'));
                if (!File.Exists(full))
                    return;
                BitmapImage img = new BitmapImage();
                img.BeginInit();
                img.CacheOption = BitmapCacheOption.OnLoad;
                img.UriSource = new Uri(full, UriKind.Absolute);
                img.DecodePixelWidth = 300;
                img.EndInit();
                im.Source = img;
            }
            catch
            {
                im.Source = null;
            }
        }

        private void TehList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            Tehnika selected = TehList.SelectedItem as Tehnika;

            if (selected != null)
            {
                NameTB.Text = selected.Name;
                InvTB.Text = selected.Inventory_number;
                CB_Kat.SelectedItem = selected.Kategoriya;
                CB_Kab.SelectedItem = selected.Kabinet;
                DateDP.SelectedDate = selected.Date_postupleniya;
                PriceTB.Text = selected.Price.ToString();
                KolTB.Text = selected.Kolichestvo.ToString();
                SostCB.SelectedItem = selected.Sostoyanie;
                imtb.Text = selected.Photo == null ? "фото не выбрано" : selected.Photo;
                ShowPhoto(selected.Photo);
            }
            else
            {
                NameTB.Text = "";
                InvTB.Text = "";
                CB_Kat.SelectedIndex = -1;
                CB_Kab.SelectedIndex = -1;
                DateDP.SelectedDate = null;
                PriceTB.Text = "";
                KolTB.Text = "";
                SostCB.SelectedIndex = -1;
                imtb.Text = "фото не выбрано";
                im.Source = null;
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            Tehnika tehnika = TehList.SelectedItem as Tehnika;
            bool novaya = (tehnika == null);

            // --- Проверка ограничения на ввод данных ---
            if (NameTB.Text.Trim().Length < 3)
            {
                MessageBox.Show("Наименование должно содержать не менее 3 символов!", "Сохранение",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            string inv = InvTB.Text.Trim();
            if (!Regex.IsMatch(inv, @"^\d{8}$"))
            {
                MessageBox.Show("Инвентарный номер должен состоять ровно из 8 цифр!", "Сохранение",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            int dubl;
            if (novaya)
                dubl = entities.Tehnika.Count(t => t.Inventory_number == inv);
            else
                dubl = entities.Tehnika.Count(t => t.Inventory_number == inv && t.Id != tehnika.Id);
            if (dubl > 0)
            {
                MessageBox.Show("Единица техники с таким инвентарным номером уже существует!", "Сохранение",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (CB_Kat.SelectedIndex == -1 || CB_Kab.SelectedIndex == -1 || SostCB.SelectedIndex == -1)
            {
                MessageBox.Show("Выберите категорию, кабинет и состояние!", "Сохранение",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (DateDP.SelectedDate == null)
            {
                MessageBox.Show("Укажите дату поступления!", "Сохранение",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            DateTime d = DateDP.SelectedDate.Value;
            if (d < new DateTime(2000, 1, 1) || d > DateTime.Today)
            {
                MessageBox.Show("Дата поступления должна быть в диапазоне от 01.01.2000 до сегодняшней даты!",
                    "Сохранение", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            int price;
            if (!int.TryParse(PriceTB.Text.Trim(), out price) || price <= 0 || price > 10000000)
            {
                MessageBox.Show("Цена должна быть положительным числом (до 10 000 000 руб.)!", "Сохранение",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            int kol;
            if (!int.TryParse(KolTB.Text.Trim(), out kol) || kol < 1 || kol > 500)
            {
                MessageBox.Show("Количество должно быть целым числом от 1 до 500!", "Сохранение",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            // --- Сохранение ---
            if (novaya)
            {
                tehnika = new Tehnika();
                entities.Tehnika.Add(tehnika);
                TehList.Items.Add(tehnika);
            }

            tehnika.Name = NameTB.Text.Trim();
            tehnika.Inventory_number = inv;
            tehnika.Kategoriya = CB_Kat.SelectedItem as Kategoriya;
            tehnika.Kabinet = CB_Kab.SelectedItem as Kabinet;
            tehnika.Date_postupleniya = d;
            tehnika.Price = price;
            tehnika.Kolichestvo = kol;
            tehnika.Sostoyanie = SostCB.SelectedItem as string;
            if (imtb.Text != "" && imtb.Text != "фото не выбрано")
                tehnika.Photo = imtb.Text;

            entities.SaveChanges();
            TehList.Items.Refresh();

            MessageBox.Show("Запись успешно сохранена!", "Сохранение",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            Tehnika delete = TehList.SelectedItem as Tehnika;
            if (delete == null)
            {
                MessageBox.Show("Выберите запись для удаления!", "Удаление",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            MessageBoxResult result = MessageBox.Show("Вы действительно хотите удалить запись «" +
                delete.Name.Trim() + "»?", "Удаление",
                MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result == MessageBoxResult.No)
                return;

            entities.Tehnika.Remove(delete);
            entities.SaveChanges();
         

            TehList.Items.Remove(delete);
            TehList.SelectedIndex = -1;
        }

        private void New_Click(object sender, RoutedEventArgs e)
        {
            TehList.SelectedIndex = -1;
            NameTB.Focus();
        }

        private void PhotoBtn_Click(object sender, RoutedEventArgs e)
        {
            Microsoft.Win32.OpenFileDialog dlg = new Microsoft.Win32.OpenFileDialog();
            dlg.Filter = "Изображения|*.jpg;*.jpeg;*.png";
            dlg.Title = "Выбор фотографии техники";

            if (dlg.ShowDialog() == true && !string.IsNullOrWhiteSpace(dlg.FileName))
            {
                // Копирование файла в папку Images рядом с программой
                string dir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images");
                if (!Directory.Exists(dir))
                    Directory.CreateDirectory(dir);

                string target = Path.Combine(dir, dlg.SafeFileName);
                File.Copy(dlg.FileName, target, true);

                imtb.Text = "Images/" + dlg.SafeFileName;
                ShowPhoto(imtb.Text);
            }
        }

        private void CatalogBtn_Click(object sender, RoutedEventArgs e)
        {
            UserWindow userWindow = new UserWindow(currentUser);
            this.Close();
            userWindow.Show();
        }

        private void KatBtn_Click(object sender, RoutedEventArgs e)
        {
            KategoriyaWindow window = new KategoriyaWindow(currentUser);
            this.Close();
            window.Show();
        }

        private void KabBtn_Click(object sender, RoutedEventArgs e)
        {
            KabinetWindow window = new KabinetWindow(currentUser);
            this.Close();
            window.Show();
        }

        private void UsersBtn_Click(object sender, RoutedEventArgs e)
        {
            UsersWindow window = new UsersWindow(currentUser);
            this.Close();
            window.Show();
        }

        private void RolesBtn_Click(object sender, RoutedEventArgs e)
        {
            RolesWindow window = new RolesWindow(currentUser);
            this.Close();
            window.Show();
        }

        private void HistoryBtn_Click(object sender, RoutedEventArgs e)
        {
            HistoryWindow window = new HistoryWindow(currentUser);
            this.Close();
            window.Show();
        }

        private void StatsBtn_Click(object sender, RoutedEventArgs e)
        {
            StatsWindow window = new StatsWindow(currentUser);
            this.Close();
            window.Show();
        }

        private void ExitBtn_Click(object sender, RoutedEventArgs e)
        {
            MainWindow mainWindow = new MainWindow();
            this.Close();
            mainWindow.Show();
        }
    }
}
