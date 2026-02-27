using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DoAn
{
    public partial class fChargeImage : Form
    {
        string username;
        bool isUV;
        DAO dao = new DAO();
        bool charge = false;
        public fChargeImage(string username, bool isUV)
        {
            this.username=username;
            this.isUV=isUV;
            InitializeComponent();
            this.StartPosition = FormStartPosition.Manual;
            this.Location = new Point(750, 350);

        }
        private string dtHinhAnh = "";
        private void btnChargeImage_Click(object sender, EventArgs e)
        {
            if (charge)
            {
                setUp();
            } else
            {
                ChargeImage();
            }
        }

        void ChargeImage()
        {
            OpenFileDialog OpenFile = new OpenFileDialog();
            string filename;
            OpenFile.Multiselect = false;
            OpenFile.Filter = "Images (*.png, *.gif, *.tif, *.tiff, *.bmp, *.jpg, *.jpeg, *.jpe, *.jfif)|*.png;*.gif;*.tif;*.tiff;*.bmp;*.jpg;*.jpeg;*.jpe;*.jfif";
            if (OpenFile.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                filename = OpenFile.FileName;
                OpenFile.Dispose();
                if (filename != "")
                {

                    System.Drawing.Image img;
                    try
                    {
                        img = System.Drawing.Image.FromFile(filename);
                        if (img != null)
                        {
                            pcImage.Image = img;

                            ImageConverter converter = new ImageConverter();
                            var bytes = (byte[])converter.ConvertTo((Bitmap)pcImage.Image, typeof(byte[]));
                            dtHinhAnh = Convert.ToBase64String(bytes);
                        }
                    }
                    catch (Exception)
                    {
                        throw;
                    }
                }
                btnChargeImage.Text = "Charge";
                charge = true;
            }
        }

        void setUp()
        {
               
                if(dao.ChargeImage(username, dtHinhAnh, isUV))
                {
                    fAnnounce f = new fAnnounce("charge Image suggest");
                   
                    this.Hide();
                    f.Show();
                }

        }

        private void fChargeImage_Load(object sender, EventArgs e)
        {
            
        }
    }
}
