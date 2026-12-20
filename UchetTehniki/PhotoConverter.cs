using System;
using System.Globalization;
using System.IO;
using System.Windows.Data;
using System.Windows.Media.Imaging;

namespace UchetTehniki
{
    /// <summary>
    /// Конвертер пути к фотографии для отображения в элементе Image
    /// </summary>
    public class PhotoConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            string path = value as string;
            if (string.IsNullOrWhiteSpace(path))
                return null;

            try
            {
                string full = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, path.Trim().Replace('/', '\\'));
                if (!File.Exists(full))
                    return null;

                BitmapImage img = new BitmapImage();
                img.BeginInit();
                img.CacheOption = BitmapCacheOption.OnLoad;
                img.UriSource = new Uri(full, UriKind.Absolute);
                img.DecodePixelWidth = 300;
                img.EndInit();
                return img;
            }
            catch
            {
                return null;
            }
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
