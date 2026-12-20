using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace UchetTehniki
{
    /// <summary>
    /// Логика взаимодействия для StatsWindow.xaml
    /// </summary>
    public partial class StatsWindow : Window
    {
        UchetTehnikiEntities entities = new UchetTehnikiEntities();
        Users currentUser;

        static SolidColorBrush cvetTitul = new SolidColorBrush(Color.FromRgb(0x2C, 0x3E, 0x50));
        static SolidColorBrush cvetSeryi = new SolidColorBrush(Color.FromRgb(0x95, 0xA5, 0xA6));
        static SolidColorBrush cvetOs = new SolidColorBrush(Color.FromRgb(0xB0, 0xBE, 0xC5));

        public StatsWindow(Users u)
        {
            InitializeComponent();

            currentUser = u;
            UserLB.Text = "Пользователь: " + u.Last_name + " " + u.First_name + " (" + u.Roles.Name + ")";
        }

        private void StatsWindow_Loaded(object sender, RoutedEventArgs e)
        {
            DrawYearChart();
            DrawTop5();
            DrawPie();
        }

        private TextBlock AddText(Canvas c, string text, double x, double y, double size, bool bold, Brush color)
        {
            TextBlock tb = new TextBlock();
            tb.Text = text;
            tb.FontSize = size;
            if (bold)
                tb.FontWeight = FontWeights.Bold;
            tb.Foreground = color;
            Canvas.SetLeft(tb, x);
            Canvas.SetTop(tb, y);
            c.Children.Add(tb);
            return tb;
        }

        // Столбчатая диаграмма: количество единиц техники по годам поступления
        private void DrawYearChart()
        {
            Canvas c = YearCanvas;
            c.Children.Clear();

            AddText(c, "Количество единиц техники по годам поступления", 20, 14, 15, true, cvetTitul);
            AddText(c, "шт. (сумма количества по записям)", 20, 36, 12, false, cvetSeryi);

            var data = entities.Tehnika.ToList()
                .GroupBy(t => t.Date_postupleniya.Year)
                .OrderBy(g => g.Key)
                .Select(g => new { Year = g.Key, Count = g.Sum(t => t.Kolichestvo) })
                .ToList();

            if (data.Count == 0)
                return;

            int max = data.Max(d => d.Count);
            if (max == 0)
                return;

            double left = 60, right = 750, topY = 70, baseY = 340;
            double plotH = baseY - topY;
            int n = data.Count;
            double step = (right - left) / n;
            double barW = step * 0.55;

            // Оси
            Line osY = new Line();
            osY.X1 = left; osY.Y1 = topY - 10; osY.X2 = left; osY.Y2 = baseY;
            osY.Stroke = cvetOs; osY.StrokeThickness = 1.5;
            c.Children.Add(osY);

            Line osX = new Line();
            osX.X1 = left; osX.Y1 = baseY; osX.X2 = right + 10; osX.Y2 = baseY;
            osX.Stroke = cvetOs; osX.StrokeThickness = 1.5;
            c.Children.Add(osX);

            for (int i = 0; i < n; i++)
            {
                double h = (double)data[i].Count / max * plotH;
                double x = left + i * step + (step - barW) / 2;

                if (h > 0)
                {
                    Rectangle bar = new Rectangle();
                    bar.Width = barW;
                    bar.Height = h;
                    bar.Fill = new SolidColorBrush(Color.FromRgb(0x4E, 0x73, 0xDF));
                    bar.RadiusX = 3;
                    bar.RadiusY = 3;
                    Canvas.SetLeft(bar, x);
                    Canvas.SetTop(bar, baseY - h);
                    c.Children.Add(bar);

                    AddText(c, data[i].Count.ToString(), x + barW / 2 - 12, baseY - h - 24, 12, true, cvetTitul);
                }

                AddText(c, data[i].Year.ToString(), left + i * step + step / 2 - 16, baseY + 10, 12, false, cvetTitul);
            }

            int total = data.Sum(d => d.Count);
            AddText(c, "Всего единиц техники: " + total, 20, 392, 12, true, cvetSeryi);
        }

        // Горизонтальные полосы: топ-5 кабинетов по количеству техники
        private void DrawTop5()
        {
            Canvas c = TopCanvas;
            c.Children.Clear();

            AddText(c, "Топ-5 кабинетов по количеству техники", 20, 14, 15, true, cvetTitul);
            AddText(c, "шт.", 20, 36, 12, false, cvetSeryi);

            var top = entities.Kabinet.ToList()
                .Select(k => new { Name = k.Nomer, Count = k.Tehnikas.Sum(t => t.Kolichestvo) })
                .OrderByDescending(x => x.Count)
                .Take(5)
                .ToList();

            if (top.Count == 0)
                return;

            int max = top.Max(x => x.Count);
            if (max == 0)
                return;

            double y = 80;
            double barX = 300;
            double barMaxW = 400;

            foreach (var item in top)
            {
                TextBlock nameTB = AddText(c, item.Name, 25, y + 7, 12, false, cvetTitul);
                nameTB.Width = 265;
                nameTB.TextTrimming = TextTrimming.CharacterEllipsis;

                double w = (double)item.Count / max * barMaxW;
                Rectangle bar = new Rectangle();
                bar.Width = w;
                bar.Height = 30;
                bar.Fill = new SolidColorBrush(Color.FromRgb(0x1C, 0xC8, 0x8A));
                bar.RadiusX = 4;
                bar.RadiusY = 4;
                Canvas.SetLeft(bar, barX);
                Canvas.SetTop(bar, y);
                c.Children.Add(bar);

                AddText(c, item.Count + " шт.", barX + w + 8, y + 7, 12, true, cvetTitul);
                y += 56;
            }

            AddText(c, "Рассчитано по количеству единиц техники, закреплённых за кабинетом",
                20, 392, 11, false, cvetSeryi);
        }

        // Круговая диаграмма: распределение техники по категориям
        private void DrawPie()
        {
            Canvas c = PieCanvas;
            c.Children.Clear();

            AddText(c, "Распределение техники по категориям", 20, 14, 15, true, cvetTitul);

            var data = entities.Kategoriya.ToList()
                .Select(k => new { Name = k.Name, Count = k.Tehnikas.Sum(t => t.Kolichestvo) })
                .Where(x => x.Count > 0)
                .ToList();

            if (data.Count == 0)
                return;

            int total = data.Sum(x => x.Count);

            Brush[] palette = new Brush[]
            {
                new SolidColorBrush(Color.FromRgb(0x4E, 0x73, 0xDF)),
                new SolidColorBrush(Color.FromRgb(0x1C, 0xC8, 0x8A)),
                new SolidColorBrush(Color.FromRgb(0x36, 0xB9, 0xCC)),
                new SolidColorBrush(Color.FromRgb(0xF6, 0xC2, 0x3E)),
                new SolidColorBrush(Color.FromRgb(0xE7, 0x4A, 0x3B)),
                new SolidColorBrush(Color.FromRgb(0x85, 0x87, 0x96)),
                new SolidColorBrush(Color.FromRgb(0xFD, 0x7E, 0x14)),
                new SolidColorBrush(Color.FromRgb(0x6F, 0x42, 0xC1))
            };

            AddText(c, "Итого единиц техники: " + total, 480, 70, 13, true, cvetTitul);

            Point center = new Point(215, 250);
            double R = 150;
            double start = -90;

            for (int i = 0; i < data.Count; i++)
            {
                double share = (double)data[i].Count / total;
                double sweep = share * 360;

                c.Children.Add(MakeSlice(center, R, start, start + sweep, palette[i % palette.Length]));
                start += sweep;

                double legendY = 100 + i * 34;

                Rectangle kv = new Rectangle();
                kv.Width = 16;
                kv.Height = 16;
                kv.Fill = palette[i % palette.Length];
                Canvas.SetLeft(kv, 480);
                Canvas.SetTop(kv, legendY);
                c.Children.Add(kv);

                string percent = string.Format("{0:0.0}", share * 100);
                TextBlock legTB = AddText(c, data[i].Name + " — " + data[i].Count + " шт. (" + percent + "%)",
                    504, legendY, 12, false, cvetTitul);
                legTB.Width = 265;
                legTB.TextTrimming = TextTrimming.CharacterEllipsis;
            }
        }

        // Построение сектора круговой диаграммы
        private Path MakeSlice(Point center, double radius, double a0, double a1, Brush fill)
        {
            StreamGeometry geom = new StreamGeometry();

            using (StreamGeometryContext ctx = geom.Open())
            {
                ctx.BeginFigure(center, true, true);
                ctx.LineTo(Polar(center, radius, a0), true, false);
                double a = a0;
                while (a < a1)
                {
                    a = Math.Min(a + 4, a1);
                    ctx.LineTo(Polar(center, radius, a), true, false);
                }
            }

            Path p = new Path();
            p.Data = geom;
            p.Fill = fill;
            p.Stroke = Brushes.White;
            p.StrokeThickness = 2;
            return p;
        }

        private Point Polar(Point c, double r, double angle)
        {
            double rad = angle * Math.PI / 180.0;
            return new Point(c.X + r * Math.Cos(rad), c.Y + r * Math.Sin(rad));
        }

        private void NazadBtn_Click(object sender, RoutedEventArgs e)
        {
            AdminWindow adminWindow = new AdminWindow(currentUser);
            this.Close();
            adminWindow.Show();
        }
    }
}
