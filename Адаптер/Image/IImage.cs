using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Адаптер.Image
{
    public interface IImage
    {
        ImageFormatType Format { get; }

        void Load(string path);
        void Save(string path);

        ImageData GetData();
        void SetData(ImageData data);
    }
}
