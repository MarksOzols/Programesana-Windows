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
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace _1_Patstavigais_MO
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Sum_Click(object sender, RoutedEventArgs e)
        {
            if (Box1.Text.Any(s => !char.IsDigit(s)))
            {
                Export.Text = "ERROR";
                var rezultats = MessageBox.Show(
                   "Delete all non digits?",
                   "ERROR",
                   MessageBoxButton.YesNo);

                if (rezultats == MessageBoxResult.Yes)
                {
                    string Numbers = new string(Box1.Text.Where(char.IsDigit).ToArray());

                    Box1.Text = Numbers;


                    int sum = 0;
                    foreach (char s in Numbers)
                    {
                        int sk = s - '0';
                        sum += sk;
                    }

                    Export.Text = sum.ToString();

                }

                else
                {
                    Export.Text = "ERROR";
                }
                return;
            }

            int summ = 0;
            foreach (char s in Box1.Text)
            {
                int sk = s - '0';
                summ += sk;
            }

            Export.Text = $"{summ}";

        }

    }
}