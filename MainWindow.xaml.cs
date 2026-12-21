/* 
    tortsous 
   
                     .-=================-.
             .-''                     ''-.
          .-'                             '-.
        .'                                   '.
       /                                       \
      /                                         \
     |                                           |
     |                                           |
     |                                           |
     |                                           |
     |                                           |
     |       /\       /\       /\       /\       |
     |      /  \     /  \     /  \     /  \      |
     |     /____\   /____\   /____\   /____\     |
     |    /______\ /______\ /______\ /______\    |
     |                                           |
      \                                         /
       '.                                     .'
         '-.                               .-'
            ''-=======================-''

 */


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

namespace NetworkMonitor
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

        private void Dashboard_Click(object sender, RoutedEventArgs e)
        {

            MessageBox.Show("Dashboard");
        }
        private void Network_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Network");
        }
        private void Connections_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Connections");
        }
        private void Settings_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Settings");
        }

    }
}

