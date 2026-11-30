using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MifMaker
{
    public class ListItem
    {
        public string Name { get; set; }
        public string FullPath { get; set; }

        public ListItem(string path)
        {
            FullPath = path;
            Name = Path.GetFileNameWithoutExtension(path);
        }

        public override string ToString()
        {
            return Name;
        }
    }


}
