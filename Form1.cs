using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PWLab4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                pictureBox1.Image = new Bitmap(ofd.FileName);
            }
        }

        private void btnRotate_Click(object sender, EventArgs e)
        {
            if (pictureBox1.Image != null)
            {
                Image img = pictureBox1.Image;
                if (radioButton90.Checked) img.RotateFlip(RotateFlipType.Rotate90FlipNone);
                else if (radioButton180.Checked) img.RotateFlip(RotateFlipType.Rotate180FlipNone);
                else if (radioButton270.Checked) img.RotateFlip(RotateFlipType.Rotate270FlipNone);

                pictureBox1.Image = img;
                pictureBox1.Refresh();
            }
        }

        private void btnUpsideDown_Click(object sender, EventArgs e)
        {
            if (pictureBox1.Image != null)
            {
                Image img = pictureBox1.Image;
                img.RotateFlip(RotateFlipType.RotateNoneFlipY);
                pictureBox1.Image = img;
                pictureBox1.Refresh();
            }
        }

        private void btnInvert_Click(object sender, EventArgs e)
        {
            if (pictureBox1.Image != null)
            {
                Bitmap bmp = new Bitmap(pictureBox1.Image);
                for (int y = 0; y < bmp.Height; y++)
                {
                    for (int x = 0; x < bmp.Width; x++)
                    {
                        Color p = bmp.GetPixel(x, y);
                        bmp.SetPixel(x, y, Color.FromArgb(255 - p.R, 255 - p.G, 255 - p.B)); //dzieki stackoverflow :)
                    }
                }
                pictureBox1.Image = bmp;
            }
        }

        private void btnOnlyGreen_Click(object sender, EventArgs e)
        {
            if (pictureBox1.Image != null)
            {
                Bitmap bmp = new Bitmap(pictureBox1.Image);
                for (int y = 0; y < bmp.Height; y++)
                {
                    for (int x = 0; x < bmp.Width; x++)
                    {
                        Color p = bmp.GetPixel(x, y);
                        if (!(p.G > p.R && p.G > p.B))
                        {
                            bmp.SetPixel(x, y, Color.Black);
                        }
                    }
                }
                pictureBox1.Image = bmp;
            }
        }
    }
}
