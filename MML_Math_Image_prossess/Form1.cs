using System;
using System.Drawing;
using System.Windows.Forms;
using System.Threading.Tasks;

namespace MML_Math_Image_prossess
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // 'async' eklenerek CS4033 hatasý düzeltildi
        private async void btnIsle_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog { Filter = "Resim|*.jpg;*.png;*.bmp" };
            if (ofd.ShowDialog() != DialogResult.OK) return;

            Bitmap bmp = new Bitmap(ofd.FileName);
            pictureBox1.Image = bmp;

            int toplam = bmp.Width * bmp.Height;
            int sayac = 0;

            for (int y = 0; y < bmp.Height; y++)
            {
                for (int x = 0; x < bmp.Width; x++)
                {
                    Color c = bmp.GetPixel(x, y);
                    // Matematiksel ters çevirme
                    bmp.SetPixel(x, y, Color.FromArgb(255 - c.R, 255 - c.G, 255 - c.B));
                    sayac++;
                }

                // Progress bar güncelleme
                if (progressBar1.Maximum != 100) progressBar1.Maximum = 100;
                progressBar1.Value = (int)((sayac * 100L) / toplam);

                // Arayüzün donmamasý için her 10 satýrda bir bekle
                if (y % 10 == 0) await Task.Delay(1);
            }

            pictureBox1.Image = bmp;
            MessageBox.Show("Ýþlem bitti!");
        }
    }
} // CS1022 eksik parantez hatasý burada kapatýldý