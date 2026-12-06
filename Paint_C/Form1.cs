using System.Drawing.Imaging;
using System.Drawing.Printing;
using System.Windows.Forms;

namespace Paint_C
{
    public partial class Form1 : Form
    {
        Bitmap bmp;
        Graphics g;
        Pen pen = new Pen(Color.Black, 3);
        bool isDrawing = false;
        Point lastPoint;

        string tool = "Êàðàíäàø";     
        Point startPoint;              
        Point currentPoint;
        float zoom = 1f;

        public Form1()
        {
            InitializeComponent();
            bmp = new Bitmap(pictureBox1.Width, pictureBox1.Height);
            g = Graphics.FromImage(bmp);
            g.Clear(Color.White);
            pictureBox1.Image = bmp;
            pictureBox1.Size = bmp.Size;

            pen.StartCap = System.Drawing.Drawing2D.LineCap.Round;
            pen.EndCap = System.Drawing.Drawing2D.LineCap.Round;

            comboBox1.SelectedIndex = 0;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (colorDialog1.ShowDialog() == DialogResult.OK)
            {
                pen.Color = colorDialog1.Color;
                button1.BackColor = colorDialog1.Color;
            }
        }

        private Point ToBmp(Point p)
        {
            return new Point((int)(p.X / zoom), (int)(p.Y / zoom));
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_MouseDown(object sender, MouseEventArgs e)
        {
            isDrawing = true;
            lastPoint = ToBmp(e.Location);
            startPoint = lastPoint;
            currentPoint = lastPoint;
        }

        private void pictureBox1_MouseMove(object sender, MouseEventArgs e)
        {
            if (!isDrawing) return;

            Point p = ToBmp(e.Location);

            if (tool == "Êàðàíäàø")
            {
                g.DrawLine(pen, lastPoint, p);
                lastPoint = p;
            }
            else
            {
                currentPoint = p;
            }

            pictureBox1.Invalidate();
        }

        private void pictureBox1_MouseUp(object sender, MouseEventArgs e)
        {
            if (isDrawing && tool != "Êàðàíäàø")
            {
                DrawShape(g, startPoint, ToBmp(e.Location));
                pictureBox1.Invalidate();
            }
            isDrawing = false;
        }

        private void btn2_Click(object sender, EventArgs e)
        {
            pen.Color = Color.White;
        }

        private void btn3_Click(object sender, EventArgs e)
        {
            g.Clear(Color.White);
            pictureBox1.Invalidate();
        }


        private void ñîõðàíèòüToolStripMenuItem_Click(object sender, EventArgs e)
        {
                if (saveFileDialog1.ShowDialog() == DialogResult.OK)
                {
                    switch (saveFileDialog1.FilterIndex)
                    {
                        case 1:
                            bmp.Save(saveFileDialog1.FileName, ImageFormat.Png);
                            break;
                        case 2:
                            bmp.Save(saveFileDialog1.FileName, ImageFormat.Jpeg);
                            break;
                        case 3:
                            bmp.Save(saveFileDialog1.FileName, ImageFormat.Bmp);
                            break;
                    }
                }
            
        }

        private void ñîçäàòüToolStripMenuItem_Click(object sender, EventArgs e)
        {
            g.Clear(Color.White);
            pictureBox1.Invalidate();
        }

        private void îòêðûòüToolStripMenuItem_Click(object sender, EventArgs e)
        {
                if (openFileDialog1.ShowDialog() == DialogResult.OK)
                {
                    using (Image img = Image.FromFile(openFileDialog1.FileName))
                    {
                        g.Clear(Color.White);
                        g.DrawImage(img, 0, 0);
                    }
                    pictureBox1.Invalidate();
                }
        }

        private void âûõîäToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            tool = comboBox1.Text;
        }

        private Rectangle GetRect(Point a, Point b)
        {
            return new Rectangle(
                Math.Min(a.X, b.X),
                Math.Min(a.Y, b.Y),
                Math.Abs(a.X - b.X),
                Math.Abs(a.Y - b.Y));
        }

        private void DrawShape(Graphics gr, Point a, Point b)
        {
            switch (tool)
            {
                case "Ëèíèÿ":
                    gr.DrawLine(pen, a, b);
                    break;
                case "Ïðÿìîóãîëüíèê":
                    gr.DrawRectangle(pen, GetRect(a, b));
                    break;
                case "Êðóã":
                    gr.DrawEllipse(pen, GetRect(a, b));
                    break;
            }
        }

        private void pictureBox1_Paint(object sender, PaintEventArgs e)
        {
            if (isDrawing && tool != "Êàðàíäàø")
            {
                e.Graphics.ScaleTransform(zoom, zoom);
                DrawShape(e.Graphics, startPoint, currentPoint);
            }

        }

        private void trackBar1_Scroll(object sender, EventArgs e)
        {
            pen.Width = trackBar1.Value;
        }

        private void óâåëè÷èòüToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (zoom < 4f)
            {
                zoom += 0.25f;
                pictureBox1.Size = new Size((int)(bmp.Width * zoom), (int)(bmp.Height * zoom));
            }
        }

        private void óìåíüøèòüToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (zoom > 0.5f)
            {
                zoom -= 0.25f;
                pictureBox1.Size = new Size((int)(bmp.Width * zoom), (int)(bmp.Height * zoom));
            }
        }

        private void âåðíóòüÈñõîäíîåToolStripMenuItem_Click(object sender, EventArgs e)
        {
            zoom = 1f;
            pictureBox1.Size = new Size((int)(bmp.Width * zoom), (int)(bmp.Height * zoom));
        }

        private void ïå÷àòüToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PrintDocument printDocument = new PrintDocument();
            printDocument.PrintPage += PrintPageHandler;

            PrintDialog printDialog = new PrintDialog();
            printDialog.Document = printDocument;

            if (printDialog.ShowDialog() == DialogResult.OK)
                printDialog.Document.Print();
        }

        void PrintPageHandler(object sender, PrintPageEventArgs e)
        {
            e.Graphics.DrawImage(bmp, e.MarginBounds);
        }
    }
}