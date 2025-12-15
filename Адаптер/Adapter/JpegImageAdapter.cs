using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Адаптер.Image;

namespace Адаптер.Adapter
{
    public class JpegImageAdapter : IImage
    {
        private readonly JpegImage _jpeg;

        public JpegImageAdapter(JpegImage jpeg)
        {
            _jpeg = jpeg;
        }

        public ImageFormatType Format => ImageFormatType.Jpeg;

        public void Load(string path)
        {
            _jpeg.LoadJpeg(path);
        }

        public void Save(string path)
        {
            _jpeg.SaveJpeg(path);
        }

        public ImageData GetData()
        {
            return new ImageData { Bitmap = _jpeg.ToBitmap() };
        }

        public void SetData(ImageData data)
        {
            if (data != null && data.Bitmap != null)
            {
                _jpeg.FromBitmap(data.Bitmap);
            }
        }
    }
}
