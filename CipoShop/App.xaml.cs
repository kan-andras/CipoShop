using CipoShop.Models;
using eKreta.Models;
using SQLite;
using System.Configuration;
using System.Data;
using System.Windows;

namespace CipoShop
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        static string database = "ciposhop.db";
        static string path = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
        public static string databasePath = System.IO.Path.Combine(path, database);
        public static Felhasznalo CurrentUser { get; set; }
        private void Application_Startup(object sender, StartupEventArgs e)
        {
            // Teszt adatok
            using (SQLiteConnection connection = new SQLiteConnection(databasePath))
            {
                connection.CreateTable<Products>();

                // Ellenőrizz, van-e már adat
                if (connection.Table<Products>().Count() == 0)
                {
                    // Adidas cipők
                    connection.Insert(new Products
                    {
                        TermekNev = "Adidas Ultraboost 22",
                        Leiras = "Futócipő kiváló kényelemmel.",
                        Ar = 129.99m,
                        Mennyiseg = 50,
                        Marka = "Adidas",
                        Suly = 0.3,
                        ImagePath = "pack://application:,,,/Images/adidasultimashow.jpg",
                        Elerhetoe = true
                    });

                    connection.Insert(new Products
                    {
                        TermekNev = "Adidas CEO-STREETTALK BOLD",
                        Leiras = "Klasszikus tornacipő.",
                        Ar = 89.99m,
                        Mennyiseg = 30,
                        Marka = "Adidas",
                        Suly = 0.25,
                        ImagePath = "pack://application:,,,/Images/adidasCEOSTREETTALKBOLD.jpg",
                        Elerhetoe = true
                    });

                    connection.Insert(new Products
                    {
                        TermekNev = "Adidas Hoops Classic",
                        Leiras = "Modern sneaker cipő",
                        Ar = 119.99m,
                        Mennyiseg = 25,
                        Marka = "Adidas",
                        Suly = 0.28,
                        ImagePath = "pack://application:,,,/Images/adidasHoopsClassic.jpg",
                        Elerhetoe = false
                    });

                    // Nike cipők
                    connection.Insert(new Products
                    {
                        TermekNev = "Nike Air Max 90",
                        Leiras = "Legendás Air Max modell",
                        Ar = 139.99m,
                        Mennyiseg = 40,
                        Marka = "Nike",
                        Suly = 0.35,
                        ImagePath = "pack://application:,,,/Images/nikeairmax90.jpg",
                        Elerhetoe = false
                    });

                    connection.Insert(new Products
                    {
                        TermekNev = "Nike Air Force 1",
                        Leiras = "Klasszikus Nike cipő",
                        Ar = 109.99m,
                        Mennyiseg = 60,
                        Marka = "Nike",
                        Suly = 0.32,
                        ImagePath = "pack://application:,,,/Images/nikeairforce1.jpg",
                        Elerhetoe = true
                    });

                    connection.Insert(new Products
                    {
                        TermekNev = "Nike React Infinity Run",
                        Leiras = "Futócipő ReactX technológiával",
                        Ar = 159.99m,
                        Mennyiseg = 20,
                        Marka = "Nike",
                        Suly = 0.29,
                        ImagePath = "pack://application:,,,/Images/nikeractinfinityrun.jpg",
                        Elerhetoe = true
                    });

                    // Dorko cipők
                    connection.Insert(new Products
                    {
                        TermekNev = "Dorko Relax",
                        Leiras = "Kényelmes hétköznapi cipő",
                        Ar = 79.99m,
                        Mennyiseg = 35,
                        Marka = "Dorko",
                        Suly = 0.24,
                        ImagePath = "pack://application:,,,/Images/dorko1.jpg",
                        Elerhetoe = true
                    });

                    connection.Insert(new Products
                    {
                        TermekNev = "Dorko Urban",
                        Leiras = "Városi stílusú cipő",
                        Ar = 84.99m,
                        Mennyiseg = 28,
                        Marka = "Dorko",
                        Suly = 0.26,
                        ImagePath = "pack://application:,,,/Images/dorko2.jpg",
                        Elerhetoe = false
                    });

                    connection.Insert(new Products
                    {
                        TermekNev = "Dorko Sport",
                        Leiras = "Sport cipő minőségi anyagokkal",
                        Ar = 94.99m,
                        Mennyiseg = 22,
                        Marka = "Dorko",
                        Suly = 0.27,
                        ImagePath = "pack://application:,,,/Images/dorko3.jpg",
                        Elerhetoe = true
                    });
                }
            }
          }
        }

}
