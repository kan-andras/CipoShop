using CipoShop.Models;
using SQLite;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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
    /// Interaction logic for UserControlProduktumok.xaml
    /// </summary>
    public partial class UserControlProduktumok : UserControl
    {
        private ObservableCollection<Products> products;

        public UserControlProduktumok()
        {
            InitializeComponent();
            LoadProducts();
        }

        private void LoadProducts()
        {
            products = new ObservableCollection<Products>();

            using (SQLiteConnection connection = new SQLiteConnection(App.databasePath))
            {
                var allProducts = connection.Table<Products>().ToList();

                foreach (var product in allProducts)
                {
                    products.Add(product);
                }
            }

            ProductsItemsControl.ItemsSource = products;
        }

        private void KosaraGomb_Click(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;
            var product = button.DataContext as Products;

            // Keressük meg a mennyiség input mezőt
            Border parentBorder = FindParent<Border>(button);
            TextBox mennyisegInput = FindChild<TextBox>(parentBorder, "MennyisegInput");

            if (mennyisegInput != null && int.TryParse(mennyisegInput.Text, out int mennyiseg) && mennyiseg > 0)
            {
                // Ide később jön a kosár logika
                MessageBox.Show($"{product.TermekNev}\nMennyiség: {mennyiseg} db\nÁr: €{product.Ar:F2}", "Kosárba adva!");
            }
            else
            {
                MessageBox.Show("Kérlek adj meg egy érvényes mennyiséget!");
            }
        }

        // Helper függvény a parent kereséshez
        private T FindParent<T>(DependencyObject child) where T : DependencyObject
        {
            DependencyObject parentObject = VisualTreeHelper.GetParent(child);

            if (parentObject == null) return null;

            T parent = parentObject as T;
            if (parent != null)
                return parent;
            else
                return FindParent<T>(parentObject);
        }

        // Helper függvény a child kereséshez
        private T FindChild<T>(DependencyObject parent, string childName) where T : DependencyObject
        {
            if (parent == null) return null;

            T foundChild = null;

            int childrenCount = VisualTreeHelper.GetChildrenCount(parent);
            for (int i = 0; i < childrenCount; i++)
            {
                DependencyObject child = VisualTreeHelper.GetChild(parent, i);
                T childType = child as T;
                if (childType == null)
                {
                    foundChild = FindChild<T>(child, childName);

                    if (foundChild != null) break;
                }
                else if (!string.IsNullOrEmpty(childName))
                {
                    var frameworkElement = child as FrameworkElement;
                    if (frameworkElement != null && frameworkElement.Name == childName)
                    {
                        foundChild = (T)child;
                        break;
                    }
                }
                else
                {
                    foundChild = (T)child;
                    break;
                }
            }

            return foundChild;
        }
    }
}
