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

namespace Лаба_3_ПиРИС
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }
<TextBox x:Name="tbLogin" HorizontalAlignment="Left" 
Margin="239,18,0,0" TextWrapping="Wrap" Text="" 
VerticalAlignment="Top" Width="120" IsEnabled="False"/> 
private void bLogin_Click(object sender, RoutedEventArgs e)
        {
    // Изменение проводим в файле MainWindow.xaml.cs 
namespace MoneyTracker
    {
        public partial class MainWindow : Window
        {
            bool Choised = false;
// Choised=false - регистрация 
// Choised=true – залогиниться
        }
        private void bEnter_Click(object sender, RoutedEventArgs e)
            {
                if (Choised == false)
                {
                    Registration(tbLogin.Text, tbPass1.Text, tbPass2.Text);
                }
                else
                {
                    Logining(tbLogin.Text, tbPass1.Text);
                }
            }

        }
    }