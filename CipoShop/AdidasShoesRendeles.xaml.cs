using CipoShop.Models;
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
    /// Interaction logic for AdidasShoesRendeles.xaml
    /// </summary>
    public partial class AdidasShoesRendeles : Window
    {
        public AdidasShoesRendeles()
        {
            InitializeComponent();
            LoadAdidasProducts();
        }

        private void LoadAdidasProducts()
        {
            try
            {
                using (SQLiteConnection connection = new SQLiteConnection(App.databasePath))
                {
                    connection.CreateTable<Products>(); // Ha még nem létezik, létrehozza

                    // Adidas cipők betöltése
                    var adidasProducts = connection.Table<Products>()
                        .Where(p => p.Marka == "Adidas")
                        .ToList();

                    if (adidasProducts.Count == 0)
                    {
                        TextBlock noDataBlock = new TextBlock()
                        {
                            Text = "Nincs elérhető Adidas cipő",
                            FontSize = 18,
                            Foreground = System.Windows.Media.Brushes.Gray,
                            HorizontalAlignment = HorizontalAlignment.Center,
                            VerticalAlignment = VerticalAlignment.Center,
                            Margin = new Thickness(20)
                        };
                        ProductsStackPanel.Children.Add(noDataBlock);
                        return;
                    }

                    foreach (var product in adidasProducts)
                    {
                        CreateProductCard(product);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Hiba az adatok betöltésekor: {ex.Message}", "Hiba");
            }
        }
        private void CreateProductCard(Products product)
        {
            Border border = new Border()
            {
                BorderBrush = System.Windows.Media.Brushes.Gray,
                BorderThickness = new Thickness(1),
                Margin = new Thickness(10),
                Padding = new Thickness(15),
                Background = System.Windows.Media.Brushes.White,
                CornerRadius = new CornerRadius(5),
                Width = 250
            };

            StackPanel stackPanel = new StackPanel();

            // Kép
            Image img = new Image()
            {
                Height = 170,
                Width = 150,
                Margin = new Thickness(0, 0, 0, 10),
                Stretch = System.Windows.Media.Stretch.UniformToFill
            };

            if (!string.IsNullOrEmpty(product.ImagePath))
            {
                try
                {
                    var imageSource = new System.Windows.Media.Imaging.BitmapImage(
                        new System.Uri(product.ImagePath, System.UriKind.RelativeOrAbsolute));
                    img.Source = imageSource;
                }
                catch
                {
                    img.Source = null; // Ha nem található a kép
                }
            }

            // Márka
            TextBlock markaBlock = new TextBlock()
            {
                Text = product.Marka,
                FontWeight = FontWeights.Bold,
                FontSize = 12,
                Foreground = System.Windows.Media.Brushes.Gray,
                Margin = new Thickness(0, 0, 0, 5)
            };

            // Termék neve
            TextBlock nevBlock = new TextBlock()
            {
                Text = product.TermekNev,
                FontWeight = FontWeights.Bold,
                FontSize = 14,
                Margin = new Thickness(0, 0, 0, 5),
                TextWrapping = TextWrapping.Wrap
            };

            // Leírás
            TextBlock leirasBlock = new TextBlock()
            {
                Text = product.Leiras,
                FontSize = 11,
                Foreground = System.Windows.Media.Brushes.DimGray,
                Margin = new Thickness(0, 0, 0, 5),
                TextWrapping = TextWrapping.Wrap,
                Height = 40
            };

            // Ár
            TextBlock arBlock = new TextBlock()
            {
                Text = $"€{product.Ar:F2}",
                FontSize = 16,
                FontWeight = FontWeights.Bold,
                Foreground = System.Windows.Media.Brushes.OrangeRed,
                Margin = new Thickness(0, 0, 0, 10)
            };

            // Mennyiség
            StackPanel mennyisegPanel = new StackPanel() { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 0, 0, 10) };
            TextBlock mennyisegLabel = new TextBlock() { Text = "Mennyiség:", VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 5, 0), FontSize = 11 };
            TextBox mennyisegInput = new TextBox() { Text = "1", Width = 40, Height = 25, Padding = new Thickness(5) };
            mennyisegPanel.Children.Add(mennyisegLabel);
            mennyisegPanel.Children.Add(mennyisegInput);

            // Kosárba gomb
            Button kosarGomb = new Button()
            {
                Content = "🛒 Kosárba",
                Height = 35,
                FontWeight = FontWeights.Bold,
                Style = (Style)Application.Current.Resources["NoHoverButtonStyle"]
            };
            kosarGomb.Click += (s, e) => KosaraGomb_Click(product, mennyisegInput);

            if (!product.Elerhetoe)
            {
                kosarGomb.IsEnabled = false;
                kosarGomb.Content = "Nincs készleten";
                kosarGomb.Background = System.Windows.Media.Brushes.Gray;
            }

            // Összeállítás
            stackPanel.Children.Add(img);
            stackPanel.Children.Add(markaBlock);
            stackPanel.Children.Add(nevBlock);
            stackPanel.Children.Add(leirasBlock);
            stackPanel.Children.Add(arBlock);
            stackPanel.Children.Add(mennyisegPanel);
            stackPanel.Children.Add(kosarGomb);

            border.Child = stackPanel;
            ProductsStackPanel.Children.Add(border);
        }

        private void KosaraGomb_Click(Products product, TextBox mennyisegInput)
        {
            if (int.TryParse(mennyisegInput.Text, out int mennyiseg) && mennyiseg > 0)
            {
                MessageBox.Show($"{product.TermekNev}\nMennyiség: {mennyiseg} db\nÁr: €{product.Ar:F2}", "Kosárba adva!");
                ThanksWindow thanksWindow = new ThanksWindow(product, mennyiseg);
                thanksWindow.Show();
                this.Close();
            }
            else
            {
                MessageBox.Show("Kérlek adj meg egy érvényes mennyiséget!");
            }
        }
}
}
