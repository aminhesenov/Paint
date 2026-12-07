using System.Drawing.Imaging;

namespace paint
{
    public partial class Form1 : Form
    {
        Bitmap bmp;
        Graphics g;
        Point p;
        bool eraser = true;
        Pen eraserPen = new Pen(Color.White, 20);

        public Form1()
        {
            InitializeComponent();
            bmp = new Bitmap(pictureBox1.Width, pictureBox1.Height);
            g = Graphics.FromImage(bmp);
            g.Clear(Color.White);
            pictureBox1.Image = bmp;
            Pen pen = new Pen(Color.Black, 3);

            comboBox1.Items.AddRange(new string[] { "Black", "Red", "Green", "Blue" });

            comboBox1.SelectedIndex = 0;

            comboBox1.SelectedIndexChanged += (s, e) =>
            {
                switch (comboBox1.SelectedIndex)
                {
                    case 0:
                        pen.Color = Color.Black;
                        break;
                    case 1:
                        pen.Color = Color.Red;
                        break;
                    case 2:
                        pen.Color = Color.Green;
                        break;
                    case 3:
                        pen.Color = Color.Blue;
                        break;
                }
            };


            pictureBox1.MouseDown += (s, e) => p = e.Location;
            pictureBox1.MouseMove += (s, e) =>
            {
                if (e.Button == MouseButtons.Left)
                {
                    g.DrawLine(pen, p, e.Location);
                    p = e.Location;
                    pictureBox1.Refresh();
                }
            };

            trackBar1.Scroll += (s, e) =>
            {
                pen.Width = trackBar1.Value;
                label1.Text = "Bold: " + trackBar1.Value.ToString();
            };

            pictureBox1.MouseMove += (s, e) =>
            {
                if (eraser)
                {
                    g.DrawLine(eraserPen, p, e.Location);
                    p = e.Location;
                    pictureBox1.Refresh();
                }
            };

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            SaveFileDialog sv=new SaveFileDialog();
            sv.Filter = "PNG Image|*.png|JPEG Image|*.jpg";
            if(sv.ShowDialog() == DialogResult.OK)
            {
                ImageFormat format = ImageFormat.Png;
                if (sv.FilterIndex == 2)
                {
                    format = ImageFormat.Jpeg;
                }
                bmp.Save(sv.FileName);
                MessageBox.Show("Image saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}
