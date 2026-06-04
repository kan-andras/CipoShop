using eKreta.Models;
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
    }

}
