using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace Cooking.Domain
{
    internal class ImageWorker
    {
        string folderPath = @"..\..\..\Images\";
        public static string PicFileName {  get; set; } = "picture.jpg";

        public string ImagePath(string imageName)
        {
            string defaultImage = "maindish.png";
            string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, folderPath, defaultImage);

            if (!String.IsNullOrEmpty(imageName) && !String.IsNullOrWhiteSpace(imageName))
            {
                string _path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, folderPath, imageName);
                if (File.Exists(_path))
                {
                    path = _path;
                }
            }
            return path;
        }
        public string getNewImage()
        {
            Microsoft.Win32.OpenFileDialog openFileDialog = new Microsoft.Win32.OpenFileDialog();
            if ((bool)openFileDialog.ShowDialog())
            {
                FileInfo fileInfo = new FileInfo(openFileDialog.FileName);
                PicFileName = System.IO.Path.GetFileName(openFileDialog.FileName);
                string distinPath = folderPath + PicFileName;
                if (!File.Exists(distinPath))
                {
                    fileInfo.CopyTo(distinPath);
                }
            }
            return PicFileName;
        }
    }
}