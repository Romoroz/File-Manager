using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Ribbon.Primitives;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace File_Manager
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    /// 

    public partial class MainWindow : Window
    {
        public string directory = @"D:\";
        public StringBuilder s = new StringBuilder();
        public List<string> d = new List<string>(6);
        private ItemModel file = new ItemModel("", null);
        private List<ItemModel> LFiles = new List<ItemModel>();
        public List<string> DFitem = new List<string>();
        public bool Window = false;
        public bool cut = false;
        int numpage = 0;
        DependencyProperty p = DependencyProperty.Register("cut", typeof(bool), typeof(ListBox));
        //DependencyObject d =

        public MainWindow()
        {
            InitializeComponent();
            DataContext = this;
            Items();
        }

        public List<string> ext = new List<string>
        {
            ".exe",
            ".bin",
            ".txt",
            ".docx",
            ".doc",
            ".png",
            ".mp3",
            ".jpeg",
            ".jpg",
            ".gif",
            ".ico",
            ".avi",
            ".mpeg4"
        };

        private void Button_Click(object sender, RoutedEventArgs e)
        {
        }

        private void TabControl_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }


        private void TextBox_TextChanged(object sender, TextChangedEventArgs e)
        {

        }

        private void files_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }

        private void files_SelectionChanged_1(object sender, SelectionChangedEventArgs e)
        {

        }

        private void files_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (e.ButtonState == e.LeftButton)
            {
                try
                {
                    if (ext.Contains(DFitem.ElementAt(files.SelectedIndex).Remove(0, DFitem.ElementAt(files.SelectedIndex).LastIndexOf(".") == -1 ? 0 : DFitem.ElementAt(files.SelectedIndex).LastIndexOf("."))))
                    {
                        Process.Start(new ProcessStartInfo() { FileName = DFitem.ElementAt(files.SelectedIndex), UseShellExecute = true });
                    }
                    else
                    {
                        if (!ext.Contains(DFitem.ElementAt(files.SelectedIndex).Remove(0, DFitem.ElementAt(files.SelectedIndex).LastIndexOf(".") == -1 ? 0 : DFitem.ElementAt(files.SelectedIndex).LastIndexOf("."))))
                        {
                             if (d.Count == 6)
                             {
                                 d.RemoveAt(d.Count - 1);
                             }
                             directory = DFitem.ElementAt(files.SelectedIndex);
                             d.Add(directory);
                             numspage();
                             files.Items.Clear();
                             DFitem.Clear();
                             Items();
                             if (Back.IsEnabled == false)
                             {
                                 Back.IsEnabled = true;
                             }
                        }
                    }
                }
                catch (ArgumentOutOfRangeException)
                {

                }
                catch(UnauthorizedAccessException)
                {
                    Process.Start(new ProcessStartInfo() { FileName = directory, UseShellExecute = true });
                    d.RemoveAt(d.IndexOf(d.Last()));
                    directory = d[d.IndexOf(d.Last())];
                    files.Items.Clear();
                    DFitem.Clear();
                    Items();
                }
                catch (Exception)
                {

                }
            }
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (d.Count >= 1)
                {
                    Back.IsEnabled = true;
                }
                if(numpage == 1)
                {
                    Back.IsEnabled = false;
                }
                numpage--;
                directory = d[numpage];
                files.Items.Clear();
                DFitem.Clear();
                Items();
                if (Forward.IsEnabled == false)
                {
                    Forward.IsEnabled = true;
                }
            }
            catch (Exception) 
            {

            }
        }

        private void Path_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.Key == Key.Enter)
            {
                try
                {
                    if (d.Count == 6)
                    {
                        d.RemoveAt(d.Count - 1);
                    }
                    files.Items.Clear();
                    DFitem.Clear();
                    directory = path.Text;
                    d.Add(directory);
                    numspage();
                    Items();
                    if (Back.IsEnabled == false)
                    {
                        Back.IsEnabled = true;
                    }
                }
                catch(Exception)
                {
                    
                }
            }
        }

        public void Items()
        {
            foreach (var item in Directory.GetDirectories(directory))
            {
                ImageSource? imageSource = null;

                FileInfo fileInfo = new FileInfo(item);
                Bitmap source =  new Bitmap("C:\\Users\\kobia\\Downloads\\folder.png");
                if (source != null)
                {
                    using (var bmp = new Bitmap("C:\\Users\\kobia\\Downloads\\folder.png"))
                    {
                        var stream = new MemoryStream();
                        bmp.Save(stream, System.Drawing.Imaging.ImageFormat.Png);
                        imageSource = BitmapFrame.Create(stream);
                    }
                }
                DFitem.Add(fileInfo.FullName);
                files.Items.Add(new ItemModel(fileInfo.Name, imageSource));
            }
            foreach (var item in Directory.GetFiles(directory))
            {
                ImageSource? imageSource = null;

                FileInfo fileInfo = new FileInfo(item);
                Icon? icon = System.Drawing.Icon.ExtractAssociatedIcon(fileInfo.FullName);
                if (icon != null)
                {
                    using (var bmp = icon.ToBitmap())
                    {
                        var stream = new MemoryStream();
                        bmp.Save(stream, System.Drawing.Imaging.ImageFormat.Png);
                        imageSource = BitmapFrame.Create(stream);
                    }
                }
                DFitem.Add(fileInfo.FullName);
                files.Items.Add(new ItemModel(fileInfo.Name, imageSource));
            }
            path.Text = directory;
        }

        private void Обзор_Click(object sender, RoutedEventArgs e)
        {
            using (var dialog = new System.Windows.Forms.FolderBrowserDialog())
            {
                dialog.InitialDirectory = path.Text;
                if(dialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                {
                    path.Text = dialog.SelectedPath;
                }
                if (Back.IsEnabled == false)
                {
                    Back.IsEnabled = true;
                }
                if (d.Count == 6)
                {
                    d.RemoveAt(d.Count - 1);
                }
                files.Items.Clear();
                DFitem.Clear();
                directory = path.Text;
                d.Add(directory);
                Items();
                numspage();
            }
        }

        private void About_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                About about = new About(); 
                About.IsEnabled = false;
                if(about.ShowDialog() == !about.IsEnabled)
                {
                    About.IsEnabled = true;
                }
            }
            catch(Exception)
            {

            }
        }

        private void Options_Click(object sender, RoutedEventArgs e)
        {         
            try
            {
                Options options = new Options();
                options.ShowDialog();
            }
            catch (Exception)
            {

            }
        }

        private void Forward_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                numpage++;
                if (numpage == d.Count - 1 || numpage == d.Count)
                {
                    Forward.IsEnabled = false;
                }
                directory = d[numpage];
                files.Items.Clear();
                DFitem.Clear();
                Items();
                if (Back.IsEnabled == false)
                {
                    Back.IsEnabled = true;
                }  
            }
            catch (Exception)
            {

            }
        }

        private void Paste_Click(object sender, RoutedEventArgs e)
        {
            if(cut == true)
            {
                Move();
                if (LFiles.Count == 0 || file == null)
                {
                    cut = false;
                }
            }
            else
            {
                try
                {
                    if (LFiles.Count > 0)
                    {
                        foreach (var file in LFiles)
                        {
                            if (!File.Exists(file.Path + file.Name) ? File.Exists(file.Path + @"\" + file.Name) : File.Exists(file.Path + file.Name))
                            {
                                int nfile = 1;
                                for (int i = 0; i < files.Items.Count; i++)
                                {
                                    if (string.Compare((files.Items[i] as ItemModel).Name, file.Name) != 0)
                                    {
                                        if (i == files.Items.Count - 1)
                                        {
                                            File.Copy((file.Path.EndsWith(@"\") ? file.Path : file.Path + @"\") + file.Name, directory + @"\" + file.Name);
                                            break;
                                        }
                                    }
                                    else
                                    {
                                        if (string.Compare((files.Items[i] as ItemModel).Name, file.Name) == 0)
                                        {
                                            string copyfile = "";
                                            for (int j = 0; j < files.Items.Count; j++)
                                            {
                                                if (string.Compare((files.Items[j] as ItemModel).Name, file.Name.Substring(0, file.Name.LastIndexOf(".")) + " - копия" + file.Name.Remove(0, file.Name.LastIndexOf("."))) == 0)
                                                {
                                                    copyfile = file.Name.Substring(0, file.Name.LastIndexOf(".")) + " - копия" + file.Name.Remove(0, file.Name.LastIndexOf("."));
                                                }
                                                else
                                                {
                                                    if (j == files.Items.Count - 1 && copyfile == "")
                                                    {
                                                        copyfile = "";
                                                    }
                                                }
                                            }
                                            if (string.Compare(file.Name.Substring(0, file.Name.LastIndexOf(".")) + " - копия" + file.Name.Remove(0, file.Name.LastIndexOf(".")), copyfile) == 0)
                                            {
                                                nfile = nfile + ((string.Compare(file.Name.Substring(0, file.Name.LastIndexOf(".")) + " - копия" + file.Name.Remove(0, file.Name.LastIndexOf(".")), copyfile) == 0) ? 1 : 0);
                                                File.Copy((file.Path.EndsWith(@"\") ? file.Path : file.Path + @"\") + file.Name, directory + @"\" + (files.Items[i] as ItemModel).Name.Substring(0, (files.Items[i] as ItemModel).Name.LastIndexOf(".")) + $" - копия ({nfile})" + (files.Items[i] as ItemModel).Name.Remove(0, (files.Items[i] as ItemModel).Name.LastIndexOf(".")));
                                                break;
                                            }
                                            else
                                            {
                                                File.Copy((file.Path.EndsWith(@"\") ? file.Path : file.Path + @"\") + file.Name, directory + @"\" + (files.Items[i] as ItemModel).Name.Substring(0, (files.Items[i] as ItemModel).Name.LastIndexOf(".")) + " - копия" + (files.Items[i] as ItemModel).Name.Remove(0, (files.Items[i] as ItemModel).Name.LastIndexOf(".")));
                                                break;
                                            }
                                        }
                                    }
                                }
                            }
                            else
                            {
                                if (!Directory.Exists(file.Path + file.Name) ? Directory.Exists(file.Path + @"\" + file.Name) : Directory.Exists(file.Path + file.Name))
                                {
                                    int nfile = 1;
                                    for (int i = 0; i < files.Items.Count; i++)
                                    {
                                        if (string.Compare((files.Items[i] as ItemModel).Name, file.Name) != 0)
                                        {
                                            if (i == files.Items.Count - 1)
                                            {
                                                CopyDir((file.Path.EndsWith(@"\") ? file.Path : file.Path + @"\") + file.Name, directory + @"\" + file.Name);
                                                break;
                                            }
                                        }
                                        else
                                        {
                                            if (string.Compare((files.Items[i] as ItemModel).Name, file.Name) == 0)
                                            {
                                                string copyfile = "";
                                                for (int j = 0; j < files.Items.Count; j++)
                                                {
                                                    if (string.Compare((files.Items[j] as ItemModel).Name, file.Name + " - копия") == 0)
                                                    {
                                                        copyfile = file.Name + " - копия";
                                                    }
                                                    else
                                                    {
                                                        if (j == files.Items.Count - 1 && copyfile == "")
                                                        {
                                                            copyfile = "";
                                                        }
                                                    }
                                                }
                                                if (string.Compare(file.Name + " - копия", copyfile) == 0)
                                                {
                                                    nfile = nfile + ((string.Compare(file.Name + " - копия", copyfile) == 0) ? 1 : 0);
                                                    CopyDir((file.Path.EndsWith(@"\") ? file.Path : file.Path + @"\") + file.Name, directory + @"\" + (files.Items[i] as ItemModel).Name + $" - копия ({nfile})");
                                                    break;
                                                }
                                                else
                                                {
                                                    CopyDir((file.Path.EndsWith(@"\") ? file.Path : file.Path + @"\") + file.Name, directory + @"\" + (files.Items[i] as ItemModel).Name + " - копия");
                                                    break;
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                            files.Items.Clear();
                            DFitem.Clear();
                            Items();
                        }
                    }
                    else
                    {
                        if (LFiles.Count == 0)
                        {

                            if (!File.Exists(file.Path + file.Name) ? File.Exists(file.Path + @"\" + file.Name) : File.Exists(file.Path + file.Name))
                            {
                                int nfile = 1;
                                for (int i = 0; i < files.Items.Count; i++)
                                {
                                    if (string.Compare((files.Items[i] as ItemModel).Name, file.Name) != 0)
                                    {
                                        if (i == files.Items.Count - 1)
                                        {
                                            File.Copy((file.Path.EndsWith(@"\") ? file.Path : file.Path + @"\") + file.Name, directory + @"\" + file.Name);
                                            break;
                                        }
                                    }
                                    else
                                    {
                                        if (string.Compare((files.Items[i] as ItemModel).Name, file.Name) == 0)
                                        {
                                            string copyfile = "";
                                            for (int j = 0; j < files.Items.Count; j++)
                                            {
                                                if (string.Compare((files.Items[j] as ItemModel).Name, file.Name.Substring(0, file.Name.LastIndexOf(".")) + " - копия" + file.Name.Remove(0, file.Name.LastIndexOf("."))) == 0)
                                                {
                                                    copyfile = file.Name.Substring(0, file.Name.LastIndexOf(".")) + " - копия" + file.Name.Remove(0, file.Name.LastIndexOf("."));
                                                }
                                                else
                                                {
                                                    if (j == files.Items.Count - 1 && copyfile == "")
                                                    {
                                                        copyfile = "";
                                                    }
                                                }
                                            }
                                            if (string.Compare(file.Name.Substring(0, file.Name.LastIndexOf(".")) + " - копия" + file.Name.Remove(0, file.Name.LastIndexOf(".")), copyfile) == 0)
                                            {
                                                nfile = nfile + ((string.Compare(file.Name.Substring(0, file.Name.LastIndexOf(".")) + " - копия" + file.Name.Remove(0, file.Name.LastIndexOf(".")), copyfile) == 0) ? 1 : 0);
                                                File.Copy((file.Path.EndsWith(@"\") ? file.Path : file.Path + @"\") + file.Name, directory + @"\" + (files.Items[i] as ItemModel).Name.Substring(0, (files.Items[i] as ItemModel).Name.LastIndexOf(".")) + $" - копия ({nfile})" + (files.Items[i] as ItemModel).Name.Remove(0, (files.Items[i] as ItemModel).Name.LastIndexOf(".")));
                                                break;
                                            }
                                            else
                                            {
                                                File.Copy((file.Path.EndsWith(@"\") ? file.Path : file.Path + @"\") + file.Name, directory + @"\" + (files.Items[i] as ItemModel).Name.Substring(0, (files.Items[i] as ItemModel).Name.LastIndexOf(".")) + " - копия" + (files.Items[i] as ItemModel).Name.Remove(0, (files.Items[i] as ItemModel).Name.LastIndexOf(".")));
                                                break;
                                            }
                                        }
                                    }
                                }
                            }
                            else
                            {
                                if (!Directory.Exists(file.Path + file.Name) ? Directory.Exists(file.Path + @"\" + file.Name) : Directory.Exists(file.Path + file.Name))
                                {
                                    int nfile = 1;
                                    for (int i = 0; i < files.Items.Count; i++)
                                    {
                                        if (string.Compare((files.Items[i] as ItemModel).Name, file.Name) != 0)
                                        {
                                            if (i == files.Items.Count - 1)
                                            {
                                                CopyDir((file.Path.EndsWith(@"\") ? file.Path : file.Path + @"\") + file.Name, directory + @"\" + file.Name);
                                                break;
                                            }
                                        }
                                        else
                                        {
                                            if (string.Compare((files.Items[i] as ItemModel).Name, file.Name) == 0)
                                            {
                                                string copyfile = "";
                                                for (int j = 0; j < files.Items.Count; j++)
                                                {
                                                    if (string.Compare((files.Items[j] as ItemModel).Name, file.Name + " - копия") == 0)
                                                    {
                                                        copyfile = file.Name + " - копия";
                                                    }
                                                    else
                                                    {
                                                        if (j == files.Items.Count - 1 && copyfile == "")
                                                        {
                                                            copyfile = "";
                                                        }
                                                    }
                                                }
                                                if (string.Compare(file.Name + " - копия", copyfile) == 0)
                                                {
                                                    nfile = nfile + ((string.Compare(file.Name + " - копия", copyfile) == 0) ? 1 : 0);
                                                    CopyDir((file.Path.EndsWith(@"\") ? file.Path : file.Path + @"\") + file.Name, directory + @"\" + (files.Items[i] as ItemModel).Name + $" - копия ({nfile})");
                                                    break;
                                                }
                                                else
                                                {
                                                    CopyDir((file.Path.EndsWith(@"\") ? file.Path : file.Path + @"\") + file.Name, directory + @"\" + (files.Items[i] as ItemModel).Name + " - копия");
                                                    break;
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                    MenuItem menu = (MenuItem)sender;
                    menu.Visibility = Visibility.Collapsed;
                    files.Items.Clear();
                    DFitem.Clear();
                    Items();
                }
                catch (ArgumentOutOfRangeException)
                {
                    files.Items.Clear();
                    DFitem.Clear();
                    Items();
                }
                catch (Exception)
                {
                    files.Items.Clear();
                    DFitem.Clear();
                    Items();
                }
            }
        }

        private void Copy_Click(object sender, RoutedEventArgs e)
        {
            MenuItem item = (MenuItem)sender;
            ContextMenu menu = (ContextMenu)item.Parent;
            MenuItem item3 = (MenuItem)menu.Items[3];
            item3.Visibility = Visibility.Visible;
            if (files.SelectedItems.Count > 1)
            {
                foreach(ItemModel file in files.SelectedItems)
                {
                    LFiles.Add(file);
                    file.Path = directory;
                }
            }
            else
            if (files.SelectedItems.Count > 0)
            { 
                file = (ItemModel)files.SelectedItem; 
            }
            file.Path = directory;
        }

        private void Cut_Click(object sender, RoutedEventArgs e)
        {
            MenuItem mitem = (MenuItem)sender;
            ContextMenu menu = (ContextMenu)mitem.Parent;
            MenuItem item3 = (MenuItem)menu.Items[3];
            item3.Visibility = Visibility.Visible;
            if (files.SelectedItems.Count > 1)
            {
                foreach (ItemModel file in files.SelectedItems)
                {
                    LFiles.Add(file);
                    file.Path = directory;
                    file.cut = true;
                }
            }
            else
            {
                if (files.SelectedItems.Count > 0)
                {
                    file = (ItemModel)files.SelectedItem;
                    file.Path = directory;
                    file.cut = true;
                }
            }
            cut = true;
        }

        private void Rename_Click(object sender, RoutedEventArgs e)
        {
            if (files.SelectedItems.Count == 1)
            {
                string name = DFitem.ElementAt(files.SelectedIndex);
                int num = name.LastIndexOf("\\") + 1;
                name = name.Remove(0, num);
                Rename rnm = new Rename(name);
                try
                {
                    rnm.ShowDialog();
                    if (!rnm.DialogResult.HasValue)
                    {
                        name = DFitem.ElementAt(files.SelectedIndex);
                        File.Move(name, name.Substring(0, num) + rnm.name);
                        files.Items.Clear();
                        DFitem.Clear();
                        Items();
                    }
                }
                catch (Exception)
                {

                }
            }
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("Вы действительно хотите удалить файл/папку?", "Удалить", MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes)
            {
                try
                {
                    if (files.SelectedItems.Count > 1)
                    {
                        foreach (ItemModel file in files.SelectedItems)
                        {
                            if (Directory.Exists(directory + @"\" + file.Name))
                            {
                                if (Directory.GetFiles(DFitem.ElementAt(files.SelectedIndex)).Count() > 0 || Directory.GetDirectories(DFitem.ElementAt(files.SelectedIndex)).Count() > 0)
                                {
                                    DelDir(DFitem.ElementAt(files.SelectedIndex));
                                    DFitem.RemoveAt(DFitem.IndexOf(directory + @"\" + file.Name));
                                }
                                else
                                {
                                    Directory.Delete(DFitem.ElementAt(files.SelectedIndex));
                                    DFitem.RemoveAt(DFitem.IndexOf(directory + @"\" + file.Name));
                                }
                            }
                            else
                            {
                                if (directory.EndsWith("\\") || directory.EndsWith(@"\"))
                                {
                                    if (File.Exists(directory + @"\" + file.Name))
                                    {
                                        File.Delete(DFitem[DFitem.IndexOf(directory + file.Name)]);
                                        DFitem.RemoveAt(DFitem.IndexOf(directory + file.Name));
                                    }
                                }
                                else
                                {
                                    if (File.Exists(directory + @"\" + file.Name))
                                    {
                                        File.Delete(DFitem[DFitem.IndexOf(directory + @"\" + file.Name)]);
                                        DFitem.RemoveAt(DFitem.IndexOf(directory + @"\" + file.Name));
                                    }
                                }
                            }
                        }
                    }
                    else
                    {
                        if (Directory.Exists(DFitem.ElementAt(files.SelectedIndex)))
                        {
                            if (Directory.GetFiles(DFitem.ElementAt(files.SelectedIndex)).Count() > 0 || Directory.GetDirectories(DFitem.ElementAt(files.SelectedIndex)).Count() > 0)
                            {
                                DelDir(DFitem.ElementAt(files.SelectedIndex));
                            }
                            else
                            {
                                Directory.Delete(DFitem.ElementAt(files.SelectedIndex));
                            }
                        }
                        else 
                        {
                            if (File.Exists(DFitem.ElementAt(files.SelectedIndex)))
                            {
                                File.Delete(DFitem.ElementAt(files.SelectedIndex));
                            }
                        }
                    }
                    files.Items.Clear();
                    DFitem.Clear();
                    Items();
                }
                catch(Exception)
                {
                }
            }
        }

        private void Create_Click(object sender, RoutedEventArgs e)
        {
            File.Create(directory + "text.txt");
            files.Items.Clear();
            DFitem.Clear();
            Items();
        }

        private void Up_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (d.Count == 6)
                {
                    d.RemoveAt(d.Count - 1);
                    numpage = 5;
                }
                d.Add(directory);
                if (directory.EndsWith("\\"))
                {
                    directory = directory.Remove(directory.Length - 1);
                }
                else if (directory.EndsWith(@"\"))
                {
                    directory = directory.Remove(directory.Length);
                }
                int num = directory.LastIndexOf("\\") + 1;
                directory = directory.Substring(0, num);
                files.Items.Clear();
                DFitem.Clear();
                Items();
                if (Back.IsEnabled == false)
                {
                    Back.IsEnabled = true;
                }
                if (Forward.IsEnabled == true)
                {
                    Forward.IsEnabled = false;
                }
                numspage();
            }
            catch (Exception)
            {

            }
        }

        private void View_Click(object sender, RoutedEventArgs e)
        {
   
        }

        private void File_Manager_Loaded(object sender, RoutedEventArgs e)
        {
            Back.IsEnabled = false;
            Forward.IsEnabled = false;
            d.Add(directory);
        }

        private void numspage()
        {
            if(d.Count!=6)
            {
                numpage++;
            }
        }

        private void Grid_SizeChanged(object sender, SizeChangedEventArgs e)
        {

        }

        private void File_Manager1_SizeChanged(object sender, SizeChangedEventArgs e)
        {
        }

        void CopyDir(string FromDir, string ToDir)
        {
            if (FromDir != ToDir.Substring(0, FromDir.Length))
            {
                Directory.CreateDirectory(ToDir);
                foreach (string s in Directory.GetDirectories(FromDir))
                {
                    CopyDir(s, ToDir + "\\" + System.IO.Path.GetFileName(s));
                }
                foreach (string s1 in Directory.GetFiles(FromDir))
                {
                    string s2 = ToDir + "\\" + System.IO.Path.GetFileName(s1);
                    File.Copy(s1, s2);
                }
            }
            else
            {
                if (FromDir == ToDir.Substring(0, FromDir.Length))
                {
                    MessageBox.Show("Не удается вставить папку в папку", "Вставить", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        void Move()
        {
            try
            {
                if (LFiles.Count > 0)
                {
                    foreach (var file in LFiles)
                    {
                        if (!File.Exists(file.Path + file.Name) ? File.Exists(file.Path + @"\" + file.Name) : File.Exists(file.Path + file.Name))
                        {
                            int nfile = 1;
                            for (int i = 0; i < files.Items.Count; i++)
                            {
                                if (string.Compare((files.Items[i] as ItemModel).Name, file.Name) != 0)
                                {
                                    if (i == files.Items.Count - 1)
                                    {
                                        File.Move((file.Path.EndsWith(@"\") ? file.Path : file.Path + @"\") + file.Name, directory + @"\" + file.Name);
                                        break;
                                    }
                                }
                                else
                                {
                                    if (string.Compare((files.Items[i] as ItemModel).Name, file.Name) == 0)
                                    {
                                        string copyfile = "";
                                        for (int j = 0; j < files.Items.Count; j++)
                                        {
                                            if (string.Compare((files.Items[j] as ItemModel).Name, file.Name.Substring(0, file.Name.LastIndexOf(".")) + " - копия" + file.Name.Remove(0, file.Name.LastIndexOf("."))) == 0)
                                            {
                                                copyfile = file.Name.Substring(0, file.Name.LastIndexOf(".")) + " - копия" + file.Name.Remove(0, file.Name.LastIndexOf("."));
                                            }
                                            else
                                            {
                                                if (j == files.Items.Count - 1 && copyfile == "")
                                                {
                                                    copyfile = "";
                                                }
                                            }
                                        }
                                        if (string.Compare(file.Name.Substring(0, file.Name.LastIndexOf(".")) + " - копия" + file.Name.Remove(0, file.Name.LastIndexOf(".")), copyfile) == 0)
                                        {
                                            nfile = nfile + ((string.Compare(file.Name.Substring(0, file.Name.LastIndexOf(".")) + " - копия" + file.Name.Remove(0, file.Name.LastIndexOf(".")), copyfile) == 0) ? 1 : 0);
                                            File.Move((file.Path.EndsWith(@"\") ? file.Path : file.Path + @"\") + file.Name, directory + @"\" + (files.Items[i] as ItemModel).Name.Substring(0, (files.Items[i] as ItemModel).Name.LastIndexOf(".")) + $" - копия ({nfile})" + (files.Items[i] as ItemModel).Name.Remove(0, (files.Items[i] as ItemModel).Name.LastIndexOf(".")));
                                            break;
                                        }
                                        else
                                        {
                                            File.Move((file.Path.EndsWith(@"\") ? file.Path : file.Path + @"\") + file.Name, directory + @"\" + (files.Items[i] as ItemModel).Name.Substring(0, (files.Items[i] as ItemModel).Name.LastIndexOf(".")) + " - копия" + (files.Items[i] as ItemModel).Name.Remove(0, (files.Items[i] as ItemModel).Name.LastIndexOf(".")));
                                            break;
                                        }
                                    }
                                }
                            }
                        }
                        else
                        {
                            if (!Directory.Exists(file.Path + file.Name) ? Directory.Exists(file.Path + @"\" + file.Name) : Directory.Exists(file.Path + file.Name))
                            {
                                int nfile = 1;
                                for (int i = 0; i < files.Items.Count; i++)
                                {
                                    if (string.Compare((files.Items[i] as ItemModel).Name, file.Name) != 0)
                                    {
                                        if (i == files.Items.Count - 1)
                                        {
                                            Directory.Move((file.Path.EndsWith(@"\") ? file.Path : file.Path + @"\") + file.Name, directory + @"\" + file.Name);
                                            break;
                                        }
                                    }
                                    else
                                    {
                                        if (string.Compare((files.Items[i] as ItemModel).Name, file.Name) == 0)
                                        {
                                            string copyfile = "";
                                            for (int j = 0; j < files.Items.Count; j++)
                                            {
                                                if (string.Compare((files.Items[j] as ItemModel).Name, file.Name + " - копия") == 0)
                                                {
                                                    copyfile = file.Name + " - копия";
                                                }
                                                else
                                                {
                                                    if (j == files.Items.Count - 1 && copyfile == "")
                                                    {
                                                        copyfile = "";
                                                    }
                                                }
                                            }
                                            if (string.Compare(file.Name + " - копия", copyfile) == 0)
                                            {
                                                nfile = nfile + ((string.Compare(file.Name + " - копия", copyfile) == 0) ? 1 : 0);
                                                Directory.Move((file.Path.EndsWith(@"\") ? file.Path : file.Path + @"\") + file.Name, directory + @"\" + (files.Items[i] as ItemModel).Name + $" - копия ({nfile})");
                                                break;
                                            }
                                            else
                                            {
                                                Directory.Move((file.Path.EndsWith(@"\") ? file.Path : file.Path + @"\") + file.Name, directory + @"\" + (files.Items[i] as ItemModel).Name + " - копия");
                                                break;
                                            }
                                        }
                                    }
                                }
                            }
                        }
                        files.Items.Clear();
                        DFitem.Clear();
                        Items();
                    }
                }
                else
                {
                    if (LFiles.Count == 0)
                    {

                        if (!File.Exists(file.Path + file.Name) ? File.Exists(file.Path + @"\" + file.Name) : File.Exists(file.Path + file.Name))
                        {
                            int nfile = 1;
                            for (int i = 0; i < files.Items.Count; i++)
                            {
                                if (string.Compare((files.Items[i] as ItemModel).Name, file.Name) != 0)
                                {
                                    if (i == files.Items.Count - 1)
                                    {
                                        File.Move((file.Path.EndsWith(@"\") ? file.Path : file.Path + @"\") + file.Name, directory + @"\" + file.Name);
                                        break;
                                    }
                                }
                                else
                                {
                                    if (string.Compare((files.Items[i] as ItemModel).Name, file.Name) == 0)
                                    {
                                        string copyfile = "";
                                        for (int j = 0; j < files.Items.Count; j++)
                                        {
                                            if (string.Compare((files.Items[j] as ItemModel).Name, file.Name.Substring(0, file.Name.LastIndexOf(".")) + " - копия" + file.Name.Remove(0, file.Name.LastIndexOf("."))) == 0)
                                            {
                                                copyfile = file.Name.Substring(0, file.Name.LastIndexOf(".")) + " - копия" + file.Name.Remove(0, file.Name.LastIndexOf("."));
                                            }
                                            else
                                            {
                                                if (j == files.Items.Count - 1 && copyfile == "")
                                                {
                                                    copyfile = "";
                                                }
                                            }
                                        }
                                        if (string.Compare(file.Name.Substring(0, file.Name.LastIndexOf(".")) + " - копия" + file.Name.Remove(0, file.Name.LastIndexOf(".")), copyfile) == 0)
                                        {
                                            nfile = nfile + ((string.Compare(file.Name.Substring(0, file.Name.LastIndexOf(".")) + " - копия" + file.Name.Remove(0, file.Name.LastIndexOf(".")), copyfile) == 0) ? 1 : 0);
                                            File.Move((file.Path.EndsWith(@"\") ? file.Path : file.Path + @"\") + file.Name, directory + @"\" + (files.Items[i] as ItemModel).Name.Substring(0, (files.Items[i] as ItemModel).Name.LastIndexOf(".")) + $" - копия ({nfile})" + (files.Items[i] as ItemModel).Name.Remove(0, (files.Items[i] as ItemModel).Name.LastIndexOf(".")));
                                            break;
                                        }
                                        else
                                        {
                                            File.Move((file.Path.EndsWith(@"\") ? file.Path : file.Path + @"\") + file.Name, directory + @"\" + (files.Items[i] as ItemModel).Name.Substring(0, (files.Items[i] as ItemModel).Name.LastIndexOf(".")) + " - копия" + (files.Items[i] as ItemModel).Name.Remove(0, (files.Items[i] as ItemModel).Name.LastIndexOf(".")));
                                            break;
                                        }
                                    }
                                }
                            }
                        }
                        else
                        {
                            if (!Directory.Exists(file.Path + file.Name) ? Directory.Exists(file.Path + @"\" + file.Name) : Directory.Exists(file.Path + file.Name))
                            {
                                int nfile = 1;
                                for (int i = 0; i < files.Items.Count; i++)
                                {
                                    if (string.Compare((files.Items[i] as ItemModel).Name, file.Name) != 0)
                                    {
                                        if (i == files.Items.Count - 1)
                                        {
                                            Directory.Move((file.Path.EndsWith(@"\") ? file.Path : file.Path + @"\") + file.Name, directory + @"\" + file.Name);
                                            break;
                                        }
                                    }
                                    else
                                    {
                                        if (string.Compare((files.Items[i] as ItemModel).Name, file.Name) == 0)
                                        {
                                            string copyfile = "";
                                            for (int j = 0; j < files.Items.Count; j++)
                                            {
                                                if (string.Compare((files.Items[j] as ItemModel).Name, file.Name + " - копия") == 0)
                                                {
                                                    copyfile = file.Name + " - копия";
                                                }
                                                else
                                                {
                                                    if (j == files.Items.Count - 1 && copyfile == "")
                                                    {
                                                        copyfile = "";
                                                    }
                                                }
                                            }
                                            if (string.Compare(file.Name + " - копия", copyfile) == 0)
                                            {
                                                nfile = nfile + ((string.Compare(file.Name + " - копия", copyfile) == 0) ? 1 : 0);
                                                Directory.Move((file.Path.EndsWith(@"\") ? file.Path : file.Path + @"\") + file.Name, directory + @"\" + (files.Items[i] as ItemModel).Name + $" - копия ({nfile})");
                                                break;
                                            }
                                            else
                                            {
                                                Directory.Move((file.Path.EndsWith(@"\") ? file.Path : file.Path + @"\") + file.Name, directory + @"\" + (files.Items[i] as ItemModel).Name + " - копия");
                                                break;
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
                files.Items.Clear();
                DFitem.Clear();
                LFiles.Clear();
                Items();
            }
            catch (ArgumentOutOfRangeException)
            {
                files.Items.Clear();
                DFitem.Clear();
                Items();
            }
            catch (Exception)
            {
                files.Items.Clear();
                DFitem.Clear();
                Items();
            }
        }

        void DelDir(string Dir)
        {
                foreach (var dirs in Directory.GetDirectories(Dir))
                    DelDir(dirs);
                foreach (var file in Directory.GetFiles(Dir))
                    File.Delete(file);
                Directory.Delete(Dir);

        }

        private void files_MouseRightButtonDown(object sender, MouseButtonEventArgs e)
        {
            if(files.SelectedItems.Count == 0)
            {
                if(MessageBox.Show("Вставить файл (файлы)/ папку (папки)?", "Вставить", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                {
                    Paste_Click(sender, e);
                }
            }
        }

        private void files_KeyDown(object sender, KeyEventArgs e)
        {
            if(files.SelectedItems.Count != 0)
            {
                if(e.Key == Key.Delete)
                {
                    Delete_Click(sender, e);
                }

                if(e.Key == Key.Enter)
                {
                    try
                    {
                        if (ext.Contains(DFitem.ElementAt(files.SelectedIndex).Remove(0, DFitem.ElementAt(files.SelectedIndex).LastIndexOf(".") == -1 ? 0 : DFitem.ElementAt(files.SelectedIndex).LastIndexOf("."))))
                        {
                            Process.Start(new ProcessStartInfo() { FileName = DFitem.ElementAt(files.SelectedIndex), UseShellExecute = true });
                        }
                        else
                        {
                            if (!ext.Contains(DFitem.ElementAt(files.SelectedIndex).Remove(0, DFitem.ElementAt(files.SelectedIndex).LastIndexOf(".") == -1 ? 0 : DFitem.ElementAt(files.SelectedIndex).LastIndexOf("."))))
                            {
                                if (d.Count == 6)
                                {
                                    d.RemoveAt(d.Count - 1);
                                }
                                directory = DFitem.ElementAt(files.SelectedIndex);
                                d.Add(directory);
                                numspage();
                                files.Items.Clear();
                                DFitem.Clear();
                                Items();
                                if (Back.IsEnabled == false)
                                {
                                    Back.IsEnabled = true;
                                }
                            }
                        }
                    }
                    catch (ArgumentOutOfRangeException)
                    {

                    }
                    catch (UnauthorizedAccessException)
                    {
                        Process.Start(new ProcessStartInfo() { FileName = directory, UseShellExecute = true });
                        d.RemoveAt(d.IndexOf(d.Last()));
                        directory = d[d.IndexOf(d.Last())];
                        files.Items.Clear();
                        DFitem.Clear();
                        Items();
                    }
                    catch (Exception)
                    {

                    }
                }
            }
        }
    }
}
