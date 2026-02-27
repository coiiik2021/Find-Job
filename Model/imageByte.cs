using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DoAn.Model
{
    public class imageByte
    {
        public imageByte() { }
        public byte[] pathToByteArray(string path)
        {
            MemoryStream m = new MemoryStream();
            Image img = Image.FromFile(path);
            img.Save(m, System.Drawing.Imaging.ImageFormat.Png);
            return m.ToArray();
            /*return File.ReadAllBytes(path);*/
        }

        public Image ByteArray(byte[] bytes)
        {   MemoryStream m = new MemoryStream(bytes);
            /*MessageBox.Show(bytes.ToString());*/
            return Image.FromStream(m);
        }
        public byte[] pathToByteArray(Image img)
        {
            MemoryStream m = new MemoryStream();
            img.Save(m, System.Drawing.Imaging.ImageFormat.Png);

            return m.ToArray();
        }


        public System.Drawing.Image ConvertStringtoImage(string commands)
        {
            byte[] photoarray = Convert.FromBase64String(commands);
            MemoryStream ms = new MemoryStream(photoarray, 0, photoarray.Length);
            ms.Write(photoarray, 0, photoarray.Length);
            System.Drawing.Image image = System.Drawing.Image.FromStream(ms);
            return image;
        }

    }
}
