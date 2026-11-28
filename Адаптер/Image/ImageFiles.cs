using System.Drawing;

namespace Адаптер.Image
{
    public static class ImageFiles
    {
        /// <summary>
        /// Завантажує копію зображення: new Bitmap(path) тримає файл заблокованим,
        /// доки існує об'єкт, тож його не можна було ні перезаписати, ні видалити.
        /// </summary>
        public static Bitmap LoadCopy(string path)
        {
            using var source = System.Drawing.Image.FromFile(path);
            return new Bitmap(source);
        }
    }
}
