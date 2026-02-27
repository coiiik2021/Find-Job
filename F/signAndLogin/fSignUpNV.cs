using DoAn.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DoAn
{
    public partial class fSignUpNV : Form
    {
        DAO dao = new DAO();

        imageByte img = new imageByte();

       
        public fSignUpNV()
        {
           
            InitializeComponent();
        }

        static bool IsAllDigits(string input)
        {
            foreach (char c in input)
            {
                if (!char.IsDigit(c))
                {
                    return false;
                }
            }
            return true;
        }

        private void btnSign_Click(object sender, EventArgs e)
        {
            UngVien uv = new UngVien(txtUserName.Text, txtPass1.Text, txtPhone.Text, txtEmail.Text, dtHinhAnh);

            if (!txtEmail.Text.EndsWith("@gmail.com"))
            {
                fAnnounce f = new fAnnounce("Email is incorrectly formatted");
                f.Show();
            }
            else if (txtPhone.Text.Length != 10 && !txtPhone.Text.StartsWith("0") && !IsAllDigits(txtPhone.Text))
            {
                fAnnounce f = new fAnnounce("Phone is incorrectly formatted");
                f.Show();
            }
            else if (txtPass1.Text != txtPass2.Text)
            {
                if (txtPass1.Text.Length < 8)
                {
                    fAnnounce f = new fAnnounce("Password must be longer than 8 characters");
                    f.Show();
                }
                else
                {
                    fAnnounce f = new fAnnounce("Password error");
                    f.Show();
                }
            }
            else if (dao.DangKiTKUngVien(uv))
            {
                
               
                fCandidateCV cv = new fCandidateCV(uv);
             
                this.Hide();
                cv.Show();
            }
            else
            {
                MessageBox.Show( "ERROR");
            }
        }


        private void guna2Button1_Click(object sender, EventArgs e)
        {
            fStart f = new fStart();
            f.Show();
            this.Close();
        }

      
        
        private string dtHinhAnh = "";
        

        private void btnChooseAvtC_Click_1(object sender, EventArgs e)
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
                            pchinhAnh.Image = img;
                        
                            ImageConverter converter = new ImageConverter();
                            var bytes = (byte[])converter.ConvertTo((Bitmap)pchinhAnh.Image, typeof(byte[]));
                            dtHinhAnh = Convert.ToBase64String(bytes);
                        }
                    }
                    catch (Exception)
                    {
                        throw;
                    }
                }
            }
        }

        /*OpenFileDialog OpenFile = new OpenFileDialog();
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
                        ptImage.Image = img;

                        ImageConverter converter = new ImageConverter();
                        var bytes = (byte[])converter.ConvertTo((Bitmap)ptImage.Image, typeof(byte[]));
                        dtHinhAnh = Convert.ToBase64String(bytes);
                    }
                }
                catch (Exception)
                {
                    throw;
                }
            }
        }*/

    }
}
