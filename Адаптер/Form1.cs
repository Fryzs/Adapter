using System.Windows.Forms;
using Адаптер.Adapter;
using Адаптер.Image;

namespace Адаптер
{
    public partial class Form1 : Form
    {
        private IImage? currentImage;

        public Form1()
        {
            InitializeComponent();
            UiTheme.Theme.Apply(this);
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

        private void ShowError(string action, Exception ex) =>
            MessageBox.Show(this, $"{action}:\n{ex.Message}", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);

        private void button1_Click(object sender, EventArgs e)
        {
            using var ofd = new OpenFileDialog();
            ofd.Title = "Виберіть зображення";
            ofd.Filter = "Image Files|*.bmp;*.jpg;*.jpeg;*.png;*.gif|All files|*.*";

            if (ofd.ShowDialog() != DialogResult.OK)
                return;

            IImage image = GetSelectedFormat(comboBox1) switch
            {
                ImageFormatType.Vector => new VectorImageAdapter(new VectorImage()),
                ImageFormatType.Bitmap => new BitmapImageAdapter(new BitmapImage()),
                ImageFormatType.Jpeg => new JpegImageAdapter(new JpegImage()),
                _ => new PngImageAdapter(new PngImage()),
            };

            try
            {
                // Не-зображення або пошкоджений файл раніше аварійно закривали програму.
                image.Load(ofd.FileName);
            }
            catch (Exception ex) when (ex is IOException or OutOfMemoryException or ArgumentException or UnauthorizedAccessException)
            {
                ShowError("Не вдалося відкрити зображення", ex);
                return;
            }

            currentImage = image;
            pictureBox1.Image = currentImage.GetData().Bitmap;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (currentImage == null)
            {
                MessageBox.Show("Спочатку завантажте зображення.");
                return;
            }

            var targetFormat = GetSelectedFormat(comboBox2);

            try
            {
                currentImage = ImageConverterService.Convert(currentImage, targetFormat);
            }
            catch (InvalidOperationException ex)
            {
                ShowError("Не вдалося конвертувати", ex);
                return;
            }

            pictureBox1.Image = currentImage.GetData().Bitmap;
            MessageBox.Show(this, "Конвертація виконана у формат: " + currentImage.Format);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (currentImage == null)
            {
                MessageBox.Show("Немає зображення для збереження.");
                return;
            }

            using var sfd = new SaveFileDialog();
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

            try
            {
                currentImage.Save(sfd.FileName);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or System.Runtime.InteropServices.ExternalException)
            {
                ShowError("Не вдалося зберегти зображення", ex);
                return;
            }
            MessageBox.Show(this, "Зображення збережено.");
        }
    }
}
