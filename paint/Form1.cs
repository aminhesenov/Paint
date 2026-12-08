using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Paint
{
    public partial class Form1 : Form
    {
        Bitmap bmp;
        Graphics g;
        Point p;
        Pen pen;
        Pen eraserPen = new Pen(Color.White, 3);
        public Form1()
        {

            InitializeComponent();

            bmp=new Bitmap(pictureBox1.Width, pictureBox1.Height);
            g= Graphics.FromImage(bmp);        
            pictureBox1.Image = bmp;
            pen = new Pen(Color.Black, 3);

           
            pictureBox1.MouseDown += (s, e) => p = e.Location;
            pictureBox1.MouseMove += (s, e) =>
            {
                if(e.Button == MouseButtons.Left)
                {
                    g.DrawLine(pen, p, e.Location);
                    p=e.Location;
                    pictureBox1.Refresh();
                }
                if (e.Button == MouseButtons.Right)
                {
                    g.DrawLine(eraserPen, p, e.Location);
                    p = e.Location;
                    pictureBox1.Refresh();
                }
            };

            trackBar1.Scroll += (s, e) =>
            {
                pen.Width = trackBar1.Value;
                eraserPen.Width = trackBar1.Value;
                label1.Text="Bold: "+trackBar1.Value;
            };

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void pictureBox1_MouseMove(object sender, MouseEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            using (ColorDialog colorDialog = new ColorDialog())
            {
                if (colorDialog.ShowDialog() == DialogResult.OK)
                {                    
                    pen.Color = colorDialog.Color;
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            g.Clear(Color.White);
            pictureBox1.Refresh();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            SaveFileDialog sv= new SaveFileDialog();
            sv.Filter = "PNG image|*.png|JPEG image|*.jpg";
            if(sv.ShowDialog() == DialogResult.OK)
            {
                ImageFormat format=ImageFormat.Png;
                if (sv.FilterIndex == 1)
                {
                    format=ImageFormat.Jpeg;
                }
                bmp.Save(sv.FileName, format);

                MessageBox.Show("Image saved successfully!", "Information",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}
