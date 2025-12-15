using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Адаптер.Image;

namespace Адаптер.Adapter
{
    public class VectorImageAdapter : IImage
    {
        private readonly VectorImage _vector;

        public VectorImageAdapter(VectorImage vector)
        {
            _vector = vector;
        }

        public ImageFormatType Format => ImageFormatType.Vector;

        public void Load(string path)
        {
            _vector.LoadSvg(path);
        }

        public void Save(string path)
        {
            _vector.SaveSvg(path);
        }

        public ImageData GetData()
        {
            var bmp = _vector.RenderToBitmap(800, 600);
            return new ImageData { Bitmap = bmp };
        }

        public void SetData(ImageData data)
        {
            if (data != null && data.Bitmap != null)
            {
                _vector.LoadFromBitmap(data.Bitmap);
            }
        }
    }
}
