using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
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
    public partial class MainWindow : Window
    {
        public string directory = @"D:\";
        public StringBuilder s = new StringBuilder();
        public List<string> d = new List<string>(6);
        public string file = "";
        public bool Window = false;


        public MainWindow()
        {
            InitializeComponent();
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
            ".gif"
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
            try
            {
                if(ext.Contains(files.SelectedItem.ToString().Remove(0, files.SelectedItem.ToString().LastIndexOf("."))))
                {
                    Process.Start(new ProcessStartInfo() { FileName = files.SelectedItem.ToString(), UseShellExecute = true });
                }
                    
            }
            catch (Exception)
            {
                directory = (string)files.SelectedItem;
                files.Items.Clear();
                Items();
            }
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (d.Count == 6)
                    d.RemoveAt(d.Count - 1);
                d.Add(directory);
                if (directory.EndsWith("\\"))
                {
                    directory = directory.Remove(directory.Length - 1);
                }
                else if(directory.EndsWith(@"\"))
                {
                    directory = directory.Remove(directory.Length);
                }
                int num = directory.LastIndexOf("\\") + 1;
                directory = directory.Substring(0, num);
                files.Items.Clear();
                Items();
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
                    files.Items.Clear();
                    directory = path.Text;
                    Items();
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
                files.Items.Add(item.ToString());
            }
            foreach (var item in Directory.GetFiles(directory))
            {
                files.Items.Add(item.ToString());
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
                files.Items.Clear();
                directory = path.Text;
                Items();
            }
        }

        private void About_Click(object sender, RoutedEventArgs e)
        {
            About? about = null;
            try
            {
                if (about.IsLoaded == false)
                {
                    about = new About();
                    about.Show();
                }
            }
            catch(Exception)
            {
                about = new About();
                about.Show();
            }

        }

        private void Options_Click(object sender, RoutedEventArgs e)
        {
            Options options = new Options();
            options.Show();
        }

        private void Forward_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                directory = d.ElementAt(0);
                files.Items.Clear();
                Items();
            }
            catch (Exception)
            {

            }
        }

        private void Paste_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                File.Copy(file, directory + @"\" + file.Remove(0, file.LastIndexOf("\\")));
                files.Items.Clear();
                Items();
            }
            catch(Exception)
            {
                File.Copy(file, directory + @"\" + file.Remove(0, file.LastIndexOf("\\")) + " - копия");
                files.Items.Clear();
                Items();
            }
        }

        private void Copy_Click(object sender, RoutedEventArgs e)
        {
            file = (string)files.SelectedItem;
        }

        private void Rename_Click(object sender, RoutedEventArgs e)
        {
            //File.Move((string)files.SelectedItem, );
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("Вы действительно хотите удалить файл/папку?", "Удалить", MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes)
            {
                File.Delete((string)files.SelectedItem);
                files.Items.Clear();
                Items();
            }
        }

        private void Create_Click(object sender, RoutedEventArgs e)
        {
            File.Create(directory + "text.txt");
            files.Items.Clear();
            Items();
        }

        private void Up_Click(object sender, RoutedEventArgs e)
        {

        }

        private void View_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}
