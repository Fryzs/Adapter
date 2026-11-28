using System;
using System.Collections.Generic;
using System.Drawing.Imaging;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Адаптер.Image
{
    public class PngImage
    {
        private Bitmap _bitmap;

        public void LoadPng(string path)
        {
            _bitmap = Адаптер.Image.ImageFiles.LoadCopy(path);
        }

        public void SavePng(string path)
        {
            if (_bitmap != null)
                _bitmap.Save(path, ImageFormat.Png);
        }

        public Bitmap ToBitmap()
        {
            return _bitmap;
        }

        public void FromBitmap(Bitmap bitmap)
        {
            _bitmap = new Bitmap(bitmap);
        }
    }
}
