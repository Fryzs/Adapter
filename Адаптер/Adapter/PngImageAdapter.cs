using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Адаптер.Image;

namespace Адаптер.Adapter
{
    public class PngImageAdapter : IImage
    {
        private readonly PngImage _png;

        public PngImageAdapter(PngImage png)
        {
            _png = png;
        }

        public ImageFormatType Format => ImageFormatType.Png;

        public void Load(string path)
        {
            _png.LoadPng(path);
        }

        public void Save(string path)
        {
            _png.SavePng(path);
        }

        public ImageData GetData()
        {
            return new ImageData { Bitmap = _png.ToBitmap() };
        }

        public void SetData(ImageData data)
        {
            if (data != null && data.Bitmap != null)
            {
                _png.FromBitmap(data.Bitmap);
            }
        }
    }
}
