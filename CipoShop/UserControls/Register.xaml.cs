using eKreta;
using eKreta.Models;
using eKreta.Services;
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
using System.Windows.Shapes;

namespace CipoShop.UserControls
{
    /// <summary>
    /// Interaction logic for Register.xaml
    /// </summary>
    public partial class Register : Window
    {
        List<Felhasznalo> felhasznalok;
        Felhasznalo kivalasztottFelhasznalo;
        public Register()
        {
            InitializeComponent();
            szerepkorComboBox.ItemsSource = Enum.GetNames(typeof(Szerepkor));
            AdatbazisLekerdezes();
            felhasznalok = new List<Felhasznalo>();
        }
        private void AdatbazisLekerdezes()
        {
            // elemek 0-ra...
            var felhasznaloRepo = new GenericRepository<Felhasznalo>(App.databasePath);
            var lekerdezes = felhasznaloRepo.GetAll();
            datagridFelhasznalok.ItemsSource = lekerdezes;

            //Gombok visszaállítása: 
            mentesBtn.Visibility = Visibility.Visible;
            modBtn.Visibility = Visibility.Hidden;
            torlesBtn.Visibility = Visibility.Hidden;
        }

        private void datagridFelhasznalok_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            //Gombok beállítása
            mentesBtn.Visibility = Visibility.Collapsed;
            modBtn.Visibility = Visibility.Visible;
            torlesBtn.Visibility = Visibility.Visible;


            // Kiválasztott user adatok az inputokba
            if (datagridFelhasznalok.SelectedItem != null)
            {
                kivalasztottFelhasznalo = (Felhasznalo)datagridFelhasznalok.SelectedItem;
                felhasznalonevText.Text = kivalasztottFelhasznalo.FelhasznaloNev;
                teljesnevText.Text = kivalasztottFelhasznalo.TeljesNev;
                szerepkorComboBox.Text = kivalasztottFelhasznalo.SzerepkorNev;
            }
        }

        private void mentesBtn_Click(object sender, RoutedEventArgs e)
        {
            //szerepkör
            string kivalasztottSzerepkorNev = (string)szerepkorComboBox.SelectedItem;
            Szerepkor kivalasztottSzerepkor = (Szerepkor)Enum.Parse(typeof(Szerepkor), kivalasztottSzerepkorNev);
            int kivalasztottSzerepkorId = (int)kivalasztottSzerepkor;

            //Felhasználó objektum összeállítása
            Felhasznalo ujFelhasznalo = new Felhasznalo(felhasznalonevText.Text,
                teljesnevText.Text, PasswordHelper.HashPassword(jelszoText.Password), kivalasztottSzerepkorId);

            //Adat insert...
            var felhasznaloRepo = new GenericRepository<Felhasznalo>(App.databasePath);
            felhasznaloRepo.Insert(ujFelhasznalo);
            //datagrid frissítés... 
            AdatbazisLekerdezes();


        }

        private void torlesBtn_Click(object sender, RoutedEventArgs e)
        {
            var felhasznaloRepo = new GenericRepository<Felhasznalo>(App.databasePath);
            felhasznaloRepo.Delete(kivalasztottFelhasznalo);
            AdatbazisLekerdezes();
        }

        private void modBtn_Click(object sender, RoutedEventArgs e)
        {
            kivalasztottFelhasznalo.FelhasznaloNev = felhasznalonevText.Text;
            kivalasztottFelhasznalo.TeljesNev = teljesnevText.Text;
            string kivalasztottSzerepkorNev = (string)szerepkorComboBox.SelectedItem;
            Szerepkor kivalasztottSzerepkor = (Szerepkor)Enum.Parse(typeof(Szerepkor), kivalasztottSzerepkorNev);
            kivalasztottFelhasznalo.Szerepkor = (int)kivalasztottSzerepkor;

            if (jelszoText.Password != "")
            {
                kivalasztottFelhasznalo.Jelszo = PasswordHelper.HashPassword(jelszoText.Password); // TODO: jelszó kódolás
            }

            var felhasznaloRepo = new GenericRepository<Felhasznalo>(App.databasePath);
            felhasznaloRepo.Update(kivalasztottFelhasznalo);

            AdatbazisLekerdezes();
        }

        private void backtoLogin_Click(object sender, RoutedEventArgs e)
        {
            UserLogin userLogin = new UserLogin();
            userLogin.Show();
            this.Close();
        }
    }
}
