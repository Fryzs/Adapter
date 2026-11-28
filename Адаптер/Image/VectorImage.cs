using System;
using System.Collections.Generic;
using System.Drawing.Imaging;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Адаптер
{
    public class VectorImage
    {
        private Bitmap _bitmap;

        public void LoadSvg(string path)
        {
            _bitmap = Адаптер.Image.ImageFiles.LoadCopy(path);
        }

        public void SaveSvg(string path)
        {
            if (_bitmap != null)
            {
                _bitmap.Save(path, ImageFormat.Png);
            }
        }

        public Bitmap RenderToBitmap(int width, int height)
        {
            if (_bitmap == null)
                return new Bitmap(width, height);

            return new Bitmap(_bitmap, width, height);
        }

        public void LoadFromBitmap(Bitmap bitmap)
        {
            _bitmap = new Bitmap(bitmap);
        }
    }
}
