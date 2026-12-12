using System;
using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace BuildMaterials
{
    /// <summary>Работа с фотографиями товаров: загрузка, уменьшение до 300x200, удаление.</summary>
    internal static class ImageHelper
    {
        public const string ImagesFolder = "Images";
        private const double MaxWidth = 300;
        private const double MaxHeight = 200;

        private static string BaseDirectory
        {
            get { return AppDomain.CurrentDomain.BaseDirectory; }
        }

        /// <summary>Картинка товара; если фото нет или файл не найден — заглушка picture.png из ресурсов.</summary>
        public static ImageSource Load(string relativePath)
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(relativePath))
                {
                    string fullPath = Path.Combine(BaseDirectory, relativePath);
                    if (File.Exists(fullPath))
                    {
                        return LoadFromFile(fullPath);
                    }
                }
            }
            catch (Exception)
            {
                // повреждённый файл — показываем заглушку
            }

            return LoadPlaceholder();
        }

        public static ImageSource LoadPlaceholder()
        {
            BitmapImage placeholder = new BitmapImage(new Uri("pack://application:,,,/Resources/picture.png"));
            placeholder.Freeze();
            return placeholder;
        }

        /// <summary>Загрузка с полным чтением файла в память, чтобы файл не блокировался (его можно заменить/удалить).</summary>
        public static BitmapImage LoadFromFile(string fullPath)
        {
            BitmapImage image = new BitmapImage();
            image.BeginInit();
            image.CacheOption = BitmapCacheOption.OnLoad;
            image.CreateOptions = BitmapCreateOptions.IgnoreImageCache;
            image.UriSource = new Uri(fullPath, UriKind.Absolute);
            image.EndInit();
            image.Freeze();
            return image;
        }

        /// <summary>Сохраняет выбранное фото в папку Images рядом с приложением (не больше 300x200) и возвращает относительный путь для БД.</summary>
        public static string SaveResized(string sourceFile, string namePrefix)
        {
            BitmapSource source = LoadFromFile(sourceFile);
            double scale = Math.Min(1.0, Math.Min(MaxWidth / source.PixelWidth, MaxHeight / source.PixelHeight));
            BitmapSource result = source;
            if (scale < 1.0)
            {
                result = new TransformedBitmap(source, new ScaleTransform(scale, scale));
            }

            JpegBitmapEncoder encoder = new JpegBitmapEncoder();
            encoder.QualityLevel = 90;
            encoder.Frames.Add(BitmapFrame.Create(result));

            string folder = Path.Combine(BaseDirectory, ImagesFolder);
            Directory.CreateDirectory(folder);
            string fileName = SafeName(namePrefix) + "_" + DateTime.Now.ToString("yyyyMMddHHmmssfff") + ".jpg";
            using (FileStream stream = new FileStream(Path.Combine(folder, fileName), FileMode.Create))
            {
                encoder.Save(stream);
            }

            return Path.Combine(ImagesFolder, fileName);
        }

        public static void DeleteFile(string relativePath)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(relativePath))
                {
                    return;
                }

                string fullPath = Path.Combine(BaseDirectory, relativePath);
                if (File.Exists(fullPath))
                {
                    File.Delete(fullPath);
                }
            }
            catch (IOException)
            {
                // файл занят другим процессом — не критично, товар уже сохранён
            }
        }

        private static string SafeName(string text)
        {
            foreach (char symbol in Path.GetInvalidFileNameChars())
            {
                text = text.Replace(symbol, '_');
            }

            return text;
        }
    }
}
