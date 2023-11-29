using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;

namespace File_Manager
{
    internal class ItemModel
    {
        public ItemModel(string name, ImageSource image)
        {
            Name = name;
            Image = image;
        }
        public ItemModel(string name, ImageSource image, string path)
        {
            Name = name;
            Image = image;
            Path = path;
        }

        public bool cut = false;
        public string Name { get; set; }
        public ImageSource Image { get; set; }

        public string Path { get; set; }
    }


}
