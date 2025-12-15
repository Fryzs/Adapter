using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Адаптер.Image
{
    public class ImageData
    {
        public int Width { get; set; }
        public int Height { get; set; }

        public Bitmap Bitmap { get; set; }

        public byte[] Pixels { get; set; }
    }

}
