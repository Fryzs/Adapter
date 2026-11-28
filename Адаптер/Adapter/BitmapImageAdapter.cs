using System;
using System.Collections.Generic;
using System.Drawing.Imaging;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Адаптер.Image;

namespace Адаптер.Adapter
{
    public class BitmapImageAdapter : IImage
    {
        private readonly BitmapImage _bitmap;

        public BitmapImageAdapter(BitmapImage bitmap)
        {
            _bitmap = bitmap;
        }

        public ImageFormatType Format => ImageFormatType.Bitmap;

        public void Load(string path)
        {
            _bitmap.LoadBitmap(path);
        }

        public void Save(string path)
        {
            _bitmap.SaveBitmap(path);
        }

        public ImageData GetData()
        {
            return new ImageData { Bitmap = _bitmap.Bitmap };
        }

        public void SetData(ImageData data)
        {
            if (data != null && data.Bitmap != null)
            {
                _bitmap.SetBitmap(data.Bitmap);
            }
        }
    }
}
