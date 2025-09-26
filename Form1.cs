using System;
using System.Media;
using System.Windows.Forms;
using System.Drawing;

namespace PictureSoundApp
{
    public partial class Form1  : Form
    {
        private TableLayoutPanel tableLayout;

        public Form1 ()
        {
            InitializeComponent();
            this.Text = "aac 2x2";
            this.Size = new Size(400, 400);

            // Create TableLayoutPanel
            tableLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 2
            };
            tableLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));

            // Add 4 PictureBoxes
            AddPictureBox("assets/img/juice.jpg", "assets/sound/wav/juice.wav", 0, 0);
            AddPictureBox("assets/img/yougurt.jpg", "assets/sound/wav/yougurt.wav", 1, 0);
            AddPictureBox("assets/img/cookie.jpg", "assets/sound/wav/cookie.wav", 0, 1);
            AddPictureBox("assets/img/nene.jpg", "assets/sound/wav/nene.wav", 1, 1);

            this.Controls.Add(tableLayout);
        }

        private void AddPictureBox(string imagePath, string soundPath, int col, int row)
        {
            PictureBox pic = new PictureBox
            {
                Dock = DockStyle.Fill,
                SizeMode = PictureBoxSizeMode.StretchImage,
                BorderStyle = BorderStyle.FixedSingle
            };

            // Load image
            try
            {
                pic.Image = Image.FromFile(imagePath);
            }
            catch
            {
                pic.BackColor = Color.LightGray;
                pic.Paint += (s, e) => e.Graphics.DrawString("No Img", this.Font, Brushes.Black, new PointF(10, 10));
            }

            // Play sound on click
            pic.Click += (s, e) =>
            {
                try
                {
                    SoundPlayer player = new SoundPlayer(soundPath);
                    player.Play();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error playing sound: " + ex.Message);
                }
            };
			pic.MouseEnter += (s, e) =>
            {
              
			   pic.BackColor = Color.LightBlue;                // highlight background
				pic.BorderStyle = BorderStyle.FixedSingle;      // show border
				this.Cursor = Cursors.Hand;  
                
            };
			
			pic.MouseLeave += (s, e) =>
            {
                pic.BackColor = Color.LightGray;              // reset background
				pic.BorderStyle = BorderStyle.None;             // remove border
				this.Cursor = Cursors.Default;     
            };

            tableLayout.Controls.Add(pic, col, row);
        }
    }
}