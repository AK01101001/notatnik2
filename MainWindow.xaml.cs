using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Microsoft.Win32;

namespace fileEditor
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {        
        string content ="";
        bool operating = false;
        public MainWindow()
        {
            InitializeComponent();
        }

        private void confirm_Click(object sender, RoutedEventArgs e)
        {
            if (caseSens.IsChecked==true)
            {
                content = content.Replace(changeFrom.Text, changeTo.Text);
            }
            else
            {
                content = content.Replace(changeFrom.Text, changeTo.Text,StringComparison.CurrentCultureIgnoreCase);
            }
            //Replace(content, changeFrom.Text, changeTo.Text);
            Text();
        }

        /*private void Replace(string content, string text1, string text2)
        {
            int index =-1;
            while (content.IndexOf(text1, index)!=-1)
            {
                index = content.IndexOf(text1, index+1);
                content.Remove(index, text2.Length).Insert(index,text2);
            }
        }*/

        private void export_Click(object sender, RoutedEventArgs e)
        {
            SaveFileDialog saveFileDialog = new();
            saveFileDialog.Filter = "Pliki textowe |*.txt";
            if (saveFileDialog.ShowDialog() == true)
            {

                File.WriteAllText(saveFileDialog.FileName,content);
            }
        }

        private void import_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openFileDialog = new();
            openFileDialog.Filter = "Pliki textowe |*.txt";
            if (openFileDialog.ShowDialog()==true)
            {
                content = File.ReadAllText(openFileDialog.FileName);
                Text();
            }            
        }

        private void Text()
        {
            operating = true;
            text.Text = content;
            operating = false;
        }

        private void text_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (!operating)
            {
                content = text.Text;
            }
        }
    }
}