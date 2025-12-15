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
                // У реальному коді варто мати SetBitmap,
                // але для демонстрації зробимо невеличкий хак:
                var tmp = new BitmapImageFieldHack(data.Bitmap);
                _bitmap.LoadBitmap(tmp.TempFilePath);
            }
        }
    }
    public class BitmapImageFieldHack
    {
        public string TempFilePath { get; }

        public BitmapImageFieldHack(Bitmap bitmap)
        {
            TempFilePath = System.IO.Path.GetTempFileName();
            bitmap.Save(TempFilePath, ImageFormat.Bmp);
        }
    }
}
