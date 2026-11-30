using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MifMaker
{

    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }


        private string GetFolder()
        {
            string folderPath = "";

            using (var dialog = new FolderBrowserDialog())
            {
                // Optional: Set a description for the dialog (shows at the top)
                dialog.Description = "Select the directory to use.";

                // Optional: Set the initial selected path
                dialog.SelectedPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);

                // Show the dialog and check if the user clicked OK
                DialogResult result = dialog.ShowDialog();

                if (result == DialogResult.OK && !string.IsNullOrWhiteSpace(dialog.SelectedPath))
                {
                    folderPath = dialog.SelectedPath;
                    // Use the selected path here (e.g., display in a TextBox)
                    MessageBox.Show($"Folder selected: {folderPath}");
                }
            }

            return folderPath;
        }

        private string GetFile()
        {
            OpenFileDialog ofd = new OpenFileDialog();

            if (ofd.ShowDialog() != DialogResult.OK)
            {
                ofd.Dispose();
                return "";
            }
            string fileName = ofd.FileName;
            ofd.Dispose();

            return fileName;
        }

        private Bitmap GetCropped(Bitmap src, int left, int top, int width, int height)
        {
            Bitmap bmp = new Bitmap(width, height, PixelFormat.Format32bppArgb);

            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.DrawImage(
                    src,
                    new Rectangle(0, 0, width, height),
                    new Rectangle(left, top, width, height),
                    GraphicsUnit.Pixel);
            }

            return bmp;
        }

        private string PadZerosOnLeft(string str, int targetSize)
        {
            int originalStringLength = str.Length;
            for (int i = 0; i < targetSize - originalStringLength; i++)
                str = "0" + str;

            return str;
        }

        private Bitmap PlaceOnBackground(Bitmap source, int width, int height)
        {
            Bitmap background = new Bitmap(width, height);

            using (Graphics g = Graphics.FromImage(background))
            {
                g.CompositingMode = CompositingMode.SourceOver;
                g.FillRectangle(Brushes.White, 0, 0, width, height);
                g.DrawImage(source, 0, 0);
            }

            return background;
        }


        private int ColorToRRRGGGBB(Color color)
        {
            if (color.R == 255 && color.G == 255 && color.B == 255)
                return 255;

            int r = (int)(color.R * 7.0f / 256.0f);
            int g = (int)(color.G * 7.0f / 256.0f);
            int b = (int)(color.B * 3.0f / 256.0f);

            return (r << 5) + (g << 2) + b;
        }

        private Color ColorToRRRGGGBBColor(Color color)
        {
            if (color.R == 255 && color.G == 255 && color.B == 255)
                return Color.Transparent;

            int r = ((int)(color.R * 7.0f / 255.0f)) << 5;
            int g = ((int)(color.G * 7.0f / 255.0f)) << 5;
            int b = ((int)(color.B * 3.0f / 255.0f)) << 6;

            if (((r >> 7) & 1) == 1) r |= 0b11111;
            if (((g >> 7) & 1) == 1) g |= 0b11111;
            if (((b >> 7) & 1) == 1) b |= 0b111111;

            return Color.FromArgb(r, g, b);
        }

        private void MakeMif(string source, string target)
        {
            Bitmap bmp = new Bitmap(source, false);

            using (var sw = new StreamWriter(target, false))
            {
                sw.WriteLine($"DEPTH = {bmp.Width * bmp.Height};");
                sw.WriteLine("WIDTH = 8;");
                sw.WriteLine("ADDRESS_RADIX = HEX;");
                sw.WriteLine("DATA_RADIX = HEX;");
                sw.WriteLine();
                sw.WriteLine("CONTENT BEGIN");

                int index = 0;

                for (int i = 0; i < bmp.Height; i++)
                    for (int j = 0; j < bmp.Width; j++)
                    {
                        int pixelColor = ColorToRRRGGGBB(bmp.GetPixel(j, i));
                        sw.WriteLine($"{PadZerosOnLeft(index.ToString("X"), 5)} : {PadZerosOnLeft(pixelColor.ToString("X"), 2)};");

                        index++;
                    }


                sw.WriteLine("END;");

            }

            bmp.Dispose();
        }


        private void PlaceOn480x640Bitmap(string source, string target)
        {
            Bitmap bmp = new Bitmap(source, false);
            Bitmap enlarged = PlaceOnBackground(bmp, 640, 480);

            enlarged.Save(target);

            bmp.Dispose();
            enlarged.Dispose();
        }


        private void CombineTilesToMif(List<string> items, string targetFile)
        {
            int numberOfItems = items.Count;

            using (var sw = new StreamWriter(targetFile, true))
            {
                sw.WriteLine($"DEPTH = {32 * 32 * 8 * numberOfItems};");
                sw.WriteLine("WIDTH = 8;");
                sw.WriteLine("ADDRESS_RADIX = HEX;");
                sw.WriteLine("DATA_RADIX = HEX;");
                sw.WriteLine();
                sw.WriteLine("CONTENT BEGIN");

                int index = 0;

                for (int itemIndex = 0; itemIndex < numberOfItems; itemIndex++)
                {
                    Bitmap bmp = new Bitmap(items[itemIndex]);

                    for (int i = 0; i < 32; i++)
                        for (int j = 0; j < 32; j++)
                        {
                            int pixelColor = ColorToRRRGGGBB(bmp.GetPixel(j, i));
                            sw.WriteLine($"{PadZerosOnLeft(index.ToString("X"), 5)} : {PadZerosOnLeft(pixelColor.ToString("X"), 2)};");

                            index++;
                        }

                    bmp.Dispose();
                }




                sw.WriteLine("END;");

            }
        }


        public void MoveItemInListbox(int direction, ListBox lb)
        {
            // Checking selected item
            if (lb.SelectedItem == null || lb.SelectedIndex < 0)
                return; // No selected item - nothing to do

            // Calculate new index using move direction
            int newIndex = lb.SelectedIndex + direction;

            // Checking bounds of the range
            if (newIndex < 0 || newIndex >= lb.Items.Count)
                return; // Index out of range - nothing to do

            object selected = lb.SelectedItem;

            // Removing removable element
            lb.Items.Remove(selected);
            // Insert it in new position
            lb.Items.Insert(newIndex, selected);
            // Restore selection
            lb.SetSelected(newIndex, true);
        }

        public void SeperateToTiles(string fileName, string targetDirectory, int width, int height)
        {
            Directory.CreateDirectory(targetDirectory);
            string tileName = Path.GetFileNameWithoutExtension(fileName) + "Tile_";

            Bitmap bmp;
            using (var fs = new FileStream(fileName, FileMode.Open, FileAccess.Read))
            using (var temp = new Bitmap(fs))
            {
                bmp = new Bitmap(temp);
            }
            int tileIndex = 0;

            for (int i = 0; i < bmp.Height / height; i++)
            {
                for (int j = 0; j < bmp.Width / width; j++)
                {
                    Bitmap tile = GetCropped(bmp, j * width, i * height, width, height);
                    string path = Path.Combine(targetDirectory, tileName + tileIndex.ToString() + ".png");
                    tile.Save(path);
                    tileIndex++;
                    tile.Dispose();
                }

                if (bmp.Width % width != 0)
                {

                    Bitmap tile = GetCropped(bmp, (bmp.Width / width) * width, i * height, bmp.Width % width, height);
                    Bitmap enlarged = PlaceOnBackground(tile, width, height);

                    enlarged.Save(Path.Combine(targetDirectory, tileName + tileIndex + ".png"));
                    tileIndex++;

                    enlarged.Dispose();
                    tile.Dispose();
                }
            }

            if (bmp.Height % height != 0)
            {
                for (int j = 0; j < bmp.Width / width; j++)
                {
                    Bitmap tile = GetCropped(bmp, j * width, (bmp.Height / height) * height, width, bmp.Height % height);
                    Bitmap enlarged = PlaceOnBackground(tile, width, height);

                    enlarged.Save(Path.Combine(targetDirectory, tileName + tileIndex + ".png"));
                    tileIndex++;

                    enlarged.Dispose();
                    tile.Dispose();
                }

                if (bmp.Width % width != 0)
                {
                    int left = (bmp.Width / width) * width;
                    int top = (bmp.Height / height) * height;

                    Bitmap tile = GetCropped(bmp, left, top, bmp.Width % width, bmp.Height % height);
                    Bitmap enlarged = PlaceOnBackground(tile, width, height);

                    enlarged.Save(Path.Combine(targetDirectory, tileName + tileIndex + ".png"));
                    tileIndex++;

                    enlarged.Dispose();
                    tile.Dispose();
                }
            }


            bmp.Dispose();
        }


        private void CombineImagesToHex(List<string> items, string targetFile)
        {
            int numberOfItems = items.Count;
            int currentAddr = 0;

            using (var sw = new StreamWriter(targetFile, false))
            {
                for (int itemIndex = 0; itemIndex < numberOfItems; itemIndex++)
                {
                    Bitmap bmp = new Bitmap(items[itemIndex]);
                    sw.WriteLine($"// Image: {Path.GetFileNameWithoutExtension(items[itemIndex])}");
                    sw.WriteLine("@" + currentAddr.ToString("X"));

                    for (int i = 0; i < bmp.Height; i++)
                    {
                        for (int j = 0; j < bmp.Width; j++)
                        {
                            int pixelColor = ColorToRRRGGGBB(bmp.GetPixel(j, i));
                            sw.Write($"{PadZerosOnLeft(pixelColor.ToString("X"), 2)} ");
                        }

                        sw.WriteLine();
                    }

                    currentAddr += bmp.Width * bmp.Height;
                    bmp.Dispose();
                }

                int nextPowerOfTwo = 1;
                while (nextPowerOfTwo < currentAddr) nextPowerOfTwo *= 2;
                sw.WriteLine($"// Padding:");
                for (int i = currentAddr; i < nextPowerOfTwo; i++)
                {
                    sw.Write("FF ");
                }
            }
        }

        public Bitmap ConvertColors(string fileName)
        {
            Bitmap bmp = new Bitmap(fileName);

            for (int i = 0; i < bmp.Height; i++)
                for (int j = 0; j < bmp.Width; j++)
                {
                    bmp.SetPixel(j, i, ColorToRRRGGGBBColor(bmp.GetPixel(j, i)));
                }

            return bmp;

        }




        // Event handlers:

        private void mainButton_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "images (*.jpg)|*.png|All files (*.*)|*.*";

            if (ofd.ShowDialog() != DialogResult.OK)
            {
                ofd.Dispose();
                return;
            }
            string fileName = ofd.FileName;
            ofd.Dispose();


            string targetDirectoryPath = Path.GetDirectoryName(fileName);
            string outputFileName = Path.GetFileNameWithoutExtension(fileName);

            MakeMif(fileName, Path.Combine(targetDirectoryPath, outputFileName + ".mif"));
        }


        private void resizeButton_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "images (*.jpg)|*.png|All files (*.*)|*.*";

            if (ofd.ShowDialog() != DialogResult.OK)
            {
                ofd.Dispose();
                return;
            }
            string fileName = ofd.FileName;
            ofd.Dispose();


            string targetDirectoryPath = Path.GetDirectoryName(fileName);
            string outputFileName = Path.GetFileNameWithoutExtension(fileName);

            PlaceOn480x640Bitmap(fileName, Path.Combine(targetDirectoryPath, outputFileName + "640x480.png"));

        }

        private void addTileButton_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "images (*.jpg)|*.png|All files (*.*)|*.*";
            ofd.Multiselect = true;

            if (ofd.ShowDialog() != DialogResult.OK)
            {
                ofd.Dispose();
                return;
            }
            string fileName = ofd.FileName;
            foreach (string file in ofd.FileNames)
            {
                tilesListBox.Items.Add(new ListItem(file));
            }

            ofd.Dispose();
        }

        private void makeTilesetMifButton_Click(object sender, EventArgs e)
        {
            int numberOfItems = tilesListBox.Items.Count;
            string targetFilePath = Path.Combine(GetFolder(), "TileSet.mif");

            List<string> tileFileNames = new List<string>();

            foreach (ListItem item in tilesListBox.Items)
            {
                tileFileNames.Add(item.FullPath);
            }

            CombineTilesToMif(tileFileNames, targetFilePath);
        }

        private void importFromTextFileButton_Click(object sender, EventArgs e)
        {
            string textFilePath = GetFile();

            if (textFilePath == "") return;

            foreach (string line in File.ReadLines(textFilePath))
            {
                tilesListBox.Items.Add(new ListItem(line));
            }

        }

        private void removeSelectedListItemButton_Click(object sender, EventArgs e)
        {
            while (tilesListBox.SelectedItems.Count > 0)
            {
                tilesListBox.Items.Remove(tilesListBox.SelectedItems[0]);
            }
        }

        private void moveTileUpButton_Click(object sender, EventArgs e)
        {
            MoveItemInListbox(-1, tilesListBox);
        }

        private void moveTileDownButton_Click(object sender, EventArgs e)
        {
            MoveItemInListbox(1, tilesListBox);
        }

        private void tileSeperatorButton_Click(object sender, EventArgs e)
        {
            string fileName = GetFile();
            if (fileName == "") return;

            string outputFileName = Path.GetFileNameWithoutExtension(fileName);
            string targetDirectoryPath = Path.Combine(Path.GetDirectoryName(fileName), outputFileName + "_Tiles");

            int width = (int)seperationWidthNumbox.Value;
            int height = (int)seperationHeightNumbox.Value;

            SeperateToTiles(fileName, targetDirectoryPath, width, height);


        }


        private void hexMakerButton_Click_1(object sender, EventArgs e)
        {
            int numberOfItems = tilesListBox.Items.Count;
            string targetFilePath = Path.Combine(GetFolder(), "images.hex");

            List<string> fileNames = new List<string>();

            foreach (ListItem item in tilesListBox.Items)
            {
                fileNames.Add(item.FullPath);
            }

            CombineImagesToHex(fileNames, targetFilePath);
        }

        private void removeAllListItemsButton_Click(object sender, EventArgs e)
        {
            while (tilesListBox.Items.Count > 0)
            {
                tilesListBox.Items.Remove(tilesListBox.Items[0]);
            }
        }

        private void previewColorConversionButton_Click(object sender, EventArgs e)
        {
            string fileName = GetFile();
            if (fileName == "") return;
            Bitmap bmp = ConvertColors(fileName);

            using (var f = new ImageDisplayForm(bmp))
            {
                f.ShowDialog();   // modal
            }
        }
    }
}
