using CipoShop.Models;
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
    /// Interaction logic for ThanksWindow.xaml
    /// </summary>
    public partial class ThanksWindow : Window
    {
        public ThanksWindow(Products product, int mennyiseg)
        {
            InitializeComponent();
            LoadOrderData(product, mennyiseg);
        }

        private void LoadOrderData(Products product, int mennyiseg)
        {
            // Termék adatok kitöltése
            tbTermekNev.Text = product.TermekNev;
            tbMarka.Text = product.Marka;
            tbLeiras.Text = product.Leiras;
            tbAr.Text = $"€{product.Ar:F2}";
            tbMennyiseg.Text = $"{mennyiseg} db";

            // Összesen ár
            decimal osszesen = product.Ar * mennyiseg;
            tbOsszesen.Text = $"€{osszesen:F2}";
        }

        private void OKButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}

