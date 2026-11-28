using System;
using System.Collections.Generic;
using System.Drawing.Imaging;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Адаптер.Image
{
    public class BitmapImage
    {
        public Bitmap Bitmap { get; private set; }

        public void LoadBitmap(string path)
        {
            Bitmap = Адаптер.Image.ImageFiles.LoadCopy(path);
        }

        public void SetBitmap(Bitmap bitmap)
        {
            Bitmap = new Bitmap(bitmap);
        }

        public void SaveBitmap(string path)
        {
            if (Bitmap != null)
                Bitmap.Save(path, ImageFormat.Bmp);
        }
    }
}
