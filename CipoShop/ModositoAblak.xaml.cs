using eKreta.Models;
using eKreta.Services;
using SQLite;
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

namespace CipoShop
{
    /// <summary>
    /// Interaction logic for ModositoAblak.xaml
    /// </summary>
    public partial class ModositoAblak : Window
    {
        private Felhasznalo currentUser;
        List<Felhasznalo> felhasznalok;
        Felhasznalo kivalasztottFelhasznalo;
        public ModositoAblak()
        {
            InitializeComponent();
            AdatbazisLekerdezes();
            LoadUserData();
            felhasznalok = new List<Felhasznalo>();
        }
        private void LoadUserData()
        {
            currentUser = App.CurrentUser;

            if (currentUser != null)
            {
                ujfelhasznalonevText.Text = currentUser.FelhasznaloNev;
                ujjelszoText.Password = currentUser.Jelszo;
                ujteljesnevText.Text = currentUser.TeljesNev;
                ujszerepkorText.Text = currentUser.SzerepkorNev;
            }
        }

        private void modBtn_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(ujfelhasznalonevText.Text))
            {
                MessageBox.Show("A felhasználónév nem lehet üres!");
                return;
            }

            if (string.IsNullOrWhiteSpace(ujteljesnevText.Text))
            {
                MessageBox.Show("A teljes név nem lehet üres!");
                return;
            }

            try
            {
                using (SQLiteConnection connection = new SQLiteConnection(App.databasePath))
                {
                    if (!string.IsNullOrEmpty(ujjelszoText.Password))
                    {
                        currentUser.Jelszo = PasswordHelper.HashPassword(ujjelszoText.Password);
                    }

                    currentUser.FelhasznaloNev = ujfelhasznalonevText.Text;
                    currentUser.TeljesNev = ujteljesnevText.Text;
                    string currentSzerepkorNev = (string)ujszerepkorText.Text;
                    Szerepkor currentSzerepkor = (Szerepkor)Enum.Parse(typeof(Szerepkor), currentSzerepkorNev);
                    currentUser.Szerepkor = (int)currentSzerepkor;


                    connection.Update(currentUser);
                    MessageBox.Show("A profil sikeresen frissítve lett!", "Siker");
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Hiba a mentéskor: {ex.Message}", "Hiba");
            }
        }
        private void AdatbazisLekerdezes()
        {
            // elemek 0-ra...
            var felhasznaloRepo = new GenericRepository<Felhasznalo>(App.databasePath);
            var lekerdezes = felhasznaloRepo.GetAll();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
