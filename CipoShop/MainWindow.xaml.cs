using CipoShop.UserControls;
using eKreta.Models;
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

namespace CipoShop
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private Felhasznalo currentUser;
        public MainWindow()
        {
            InitializeComponent();
        }

        private void felhasznaloMenu_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            currentUser = App.CurrentUser;
            contentPanel.Children.Clear();

            // A UserProfile oldal betöltése
            UserControlProfile userProfilePage = new UserControlProfile();
            contentPanel.Children.Add(userProfilePage);
        }

        private void rendeles_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            contentPanel.Children.Clear();
            UserControlRendeles rendelespage = new UserControlRendeles();
            contentPanel.Children.Add(rendelespage);
        }

        private void OsszegzesMenu_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {

        }

        private void kilepesMenu_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            App.Current.Shutdown();
        }
    }
}