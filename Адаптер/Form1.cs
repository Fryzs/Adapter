using System.Windows.Forms;
using Адаптер.Adapter;
using Адаптер.Image;

namespace Адаптер
{
    public partial class Form1 : Form
    {
        private IImage currentImage;

        public Form1()
        {
            InitializeComponent();
            InitFormatCombos();
        }
        private void InitFormatCombos()
        {
            var names = Enum.GetNames(typeof(ImageFormatType));
            this.comboBox1.Items.AddRange(names);
            this.comboBox2.Items.AddRange(names);

            if (comboBox1.Items.Count > 0)
                comboBox1.SelectedIndex = 1; // Bitmap
            if (comboBox2.Items.Count > 0)
                comboBox2.SelectedIndex = 2; // Jpeg
        }
        private ImageFormatType GetSelectedFormat(ComboBox combo)
        {
            if (combo.SelectedItem == null)
                return ImageFormatType.Bitmap;

            return (ImageFormatType)Enum.Parse(typeof(ImageFormatType), combo.SelectedItem.ToString());
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            var ofd = new OpenFileDialog();
            ofd.Title = "Виберіть зображення";
            ofd.Filter = "Image Files|*.bmp;*.jpg;*.jpeg;*.png;*.gif|All files|*.*";

            if (ofd.ShowDialog() != DialogResult.OK)
                return;

            var sourceFormat = GetSelectedFormat(comboBox1);

            switch (sourceFormat)
            {
                case ImageFormatType.Vector:
                    currentImage = new VectorImageAdapter(new VectorImage());
                    break;
                case ImageFormatType.Bitmap:
                    currentImage = new BitmapImageAdapter(new BitmapImage());
                    break;
                case ImageFormatType.Jpeg:
                    currentImage = new JpegImageAdapter(new JpegImage());
                    break;
                case ImageFormatType.Png:
                default:
                    currentImage = new PngImageAdapter(new PngImage());
                    break;
            }

            currentImage.Load(ofd.FileName);

            var data = currentImage.GetData();
            pictureBox1.Image = data.Bitmap;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (currentImage == null)
            {
                MessageBox.Show("Спочатку завантажте зображення.");
                return;
            }

            var targetFormat = GetSelectedFormat(comboBox2);

            currentImage = ImageConverterService.Convert(currentImage, targetFormat);

            var data = currentImage.GetData();
            pictureBox1.Image = data.Bitmap;

            MessageBox.Show("Конвертація виконана у формат: " + currentImage.Format);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (currentImage == null)
            {
                MessageBox.Show("Немає зображення для збереження.");
                return;
            }

            var sfd = new SaveFileDialog();
            sfd.Title = "Зберегти зображення";

            switch (currentImage.Format)
            {
                case ImageFormatType.Bitmap:
                    sfd.Filter = "Bitmap Image|*.bmp|All files|*.*";
                    break;
                case ImageFormatType.Jpeg:
                    sfd.Filter = "JPEG Image|*.jpg;*.jpeg|All files|*.*";
                    break;
                case ImageFormatType.Png:
                    sfd.Filter = "PNG Image|*.png|All files|*.*";
                    break;
                case ImageFormatType.Vector:
                default:
                    sfd.Filter = "PNG|*.png|All files|*.*";
                    break;
            }

            if (sfd.ShowDialog() != DialogResult.OK)
                return;

            currentImage.Save(sfd.FileName);
            MessageBox.Show("Зображення збережено.");
        }
    }
}
