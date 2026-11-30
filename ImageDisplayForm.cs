using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MifMaker
{
    public partial class ImageDisplayForm : Form
    {
        Bitmap _bmp;

        public ImageDisplayForm(Bitmap bmp)
        {
            InitializeComponent();
            _bmp = (Bitmap)bmp.Clone();

            pictureDisplay.SizeMode = PictureBoxSizeMode.Zoom;
            pictureDisplay.Image = _bmp;
        }

        private void ImageDisplayForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            pictureDisplay.Image = null;
            _bmp.Dispose();
        }
    }
}
