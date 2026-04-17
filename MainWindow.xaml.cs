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
using System;
using System.Runtime.InteropServices;
using System.Diagnostics;
using System.Threading.Tasks;
using System.Linq;
using System.Collections.ObjectModel;
using System.IO;


namespace WpfApp1
{

    public class FileItem
    {
        public string Name { get; set; } = string.Empty;
        public string FullPath { get; set; } = string.Empty;
        public string Size { get; set; } = string.Empty;
    }



    public partial class MainWindow : Window
    {
        private Random rnd = new Random();

        public MainWindow()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            int randomNumber = rnd.Next(1, 101); 
            MessageBox.Show($"Generated random number: {randomNumber}");
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            char randomChar = (char)rnd.Next('A', 'Z' + 1);
            MessageBox.Show($"Generated random character: {randomChar}");
        }

        private void Button_Click_2(object sender, RoutedEventArgs e)
        {
            string specialChars = "!@#$%^&*()_+-=[]{}|;':,.<>/?";
            char randomChar = specialChars[rnd.Next(specialChars.Length)];
            MessageBox.Show($"Generated random special character: {randomChar}");
        }

        private async void Button_Click_3(object sender, RoutedEventArgs e)
        {
            Task<int> num = Task.Run(() => rnd.Next(1, 101));
            Task<char> charTask = Task.Run(() => (char)rnd.Next('A', 'Z' + 1));
            Task<char> specialCharTask = Task.Run(() =>
            {
                string specialChars = "!@#$%^&*()_+-=[]{}|;':,.<>/?";
                return specialChars[rnd.Next(specialChars.Length)];
            });

            await Task.WhenAll(num, charTask, specialCharTask);

            MessageBox.Show($"Generated random number: {num.Result}\nGenerated random character: {charTask.Result}\nGenerated random special character: {specialCharTask.Result}");
        }
    }
}