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
        List<Felhasznalo> felhasznalok;
        Felhasznalo kivalasztottFelhasznalo;
        public UserControlProfile()
        {
            InitializeComponent();
            LoadUserData();
        }
        private void LoadUserData()
        {
            // Feltételezem, hogy van egy static CurrentUser az Application-ben vagy egy SessionManager-ben
            // Ha máshol van tárolva, módosítsd ezt az adatforrást

            var currentUser = App.CurrentUser; // vagy: SessionManager.GetCurrentUser()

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
            if(Szerepkor.Admin.ToString() != tbSzerepkorNev.Text)
            {
                MessageBox.Show("Csak adminisztrátorok szerkeszthetik a profiljukat.");
                return;
            }
            
            // Itt nyitnál meg egy szerkesztő ablakot
            MessageBox.Show("Szerkesztés funkció még nincs implementálva");
        }
    }
}
