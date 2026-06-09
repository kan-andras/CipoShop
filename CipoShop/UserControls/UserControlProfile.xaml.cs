using eKreta.Models;
using System;
using System.Collections.Generic;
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

namespace CipoShop.UserControls
{
   
    /// <summary>
    /// Interaction logic for UserControlProfile.xaml
    /// </summary>
    public partial class UserControlProfile : UserControl
    {
        private Felhasznalo currentUser;
        List<Felhasznalo> felhasznalok;
        Felhasznalo kivalasztottFelhasznalo;
        public UserControlProfile()
        {
            InitializeComponent();
            LoadUserData();
        }
        private void LoadUserData()
        {

            var currentUser = App.CurrentUser;

            if (currentUser != null)
            {
                tbUserId.Text = currentUser.Id.ToString();
                tbFelhasznaloNev.Text = currentUser.FelhasznaloNev;
                tbJelszo.Text = currentUser.Jelszo;
                tbTeljesNev.Text = currentUser.TeljesNev;
                tbSzerepkorNev.Text = currentUser.SzerepkorNev;
            }
        }

        private void EditButton_Click(object sender, System.Windows.RoutedEventArgs e)
        {
            var currentUser = App.CurrentUser;
            if (Szerepkor.Admin.ToString() != tbSzerepkorNev.Text)
            {
                MessageBox.Show("Csak adminisztrátorok szerkeszthetik a profiljukat.");
                return;
            }
            else
            {
                
              ModositoAblak modositoAblak = new ModositoAblak();
              modositoAblak.Show();
              this.Visibility = Visibility.Collapsed; // Elrejti a profil nézetet, amíg a módosító ablak nyitva van
            }
        }
    }
}
