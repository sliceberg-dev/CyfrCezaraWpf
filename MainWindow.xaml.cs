

using System;
using System.Text;
using System.Windows;

namespace CyfrCezaraWpf
{
    public partial class MainWindow : Window
    {
      
        private const string studentNumber = "123456";

        public MainWindow()
        {
            InitializeComponent();
            Title = $"Szyfrowanie. Wykonane przez {studentNumber}";
        }

        private void BtnEncrypt_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(txtKey.Text.Trim(), out int key))
            {
                MessageBox.Show("Podaj poprawną wartość klucza (liczba całkowita).", "Błąd", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtKey.Focus();
                return;
            }

            txtOutput.Text = CaesarEncrypt(txtInput.Text, key);
        }

        private void BtnClear_Click(object sender, RoutedEventArgs e)
        {
            txtKey.Clear();
            txtInput.Clear();
            txtOutput.Clear();
            txtKey.Focus();
        }

        private static string CaesarEncrypt(string input, int key)
        {
            if (string.IsNullOrEmpty(input))
                return string.Empty;

            
            int k = ((key % 26) + 26) % 26;
            var sb = new StringBuilder(input.Length);

            foreach (char ch in input)
            {
                if (ch >= 'a' && ch <= 'z')
                {
                    char c = (char)('a' + (ch - 'a' + k) % 26);
                    sb.Append(c);
                }
                else if (ch >= 'A' && ch <= 'Z')
                {
                    char c = (char)('A' + (ch - 'A' + k) % 26);
                    sb.Append(c);
                }
                else
                {
                
                    sb.Append(ch);
                }
            }

            return sb.ToString();
        }
    }
}