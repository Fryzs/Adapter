using System;
using System.Collections.Generic;
using System.Drawing.Imaging;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Адаптер.Image;

namespace Адаптер.Adapter
{
    public static class ImageConverterService
    {
        public static IImage Convert(IImage source, ImageFormatType targetFormat)
        {
            ImageData data = source.GetData();
            if (data == null || data.Bitmap == null)
                throw new InvalidOperationException("Немає даних зображення.");

            switch (targetFormat)
            {
                case ImageFormatType.Vector:
                    {
                        var v = new VectorImage();
                        var adapter = new VectorImageAdapter(v);
                        adapter.SetData(data);
                        return adapter;
                    }
                case ImageFormatType.Bitmap:
                    {
                        var b = new BitmapImage();
                        string temp = System.IO.Path.GetTempFileName();
                        data.Bitmap.Save(temp, ImageFormat.Bmp);
                        b.LoadBitmap(temp);
                        return new BitmapImageAdapter(b);
                    }
                case ImageFormatType.Jpeg:
                    {
                        var j = new JpegImage();
                        j.FromBitmap(data.Bitmap);
                        return new JpegImageAdapter(j);
                    }
                case ImageFormatType.Png:
                default:
                    {
                        var p = new PngImage();
                        p.FromBitmap(data.Bitmap);
                        return new PngImageAdapter(p);
                    }
            }
        }
    }
}
