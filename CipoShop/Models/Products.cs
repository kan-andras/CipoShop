using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CipoShop.Models
{
    public class Products
    {
        public Products()
        {
        
        }

        public Products(int id, string termekNev, string leiras, decimal ar, int mennyiseg, string marka, double suly, string imagePath, bool elerhetoe)
        {
            Id = id;
            TermekNev = termekNev;
            Leiras = leiras;
            Ar = ar;
            Mennyiseg = mennyiseg;
            Marka = marka;
            Suly = suly;
            ImagePath = imagePath;
            Elerhetoe = elerhetoe;
        }

        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        public string TermekNev { get; set; }
        public string Leiras { get; set; }
        public decimal Ar { get; set; }
        public int Mennyiseg { get; set; }
        public string Marka { get; set; }
        public double Suly { get; set; }
        public string ImagePath { get; set; } 
        public bool Elerhetoe { get; set; }


    }
}
