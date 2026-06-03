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


        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        public string TermekNev;
        public string Leiras;
        public decimal Ar;
        public int Mennyiseg;
        public string Marka;
        public double Suly;
        public bool Elerhetoe;

        public Products(int id, string termekNev, string leiras, decimal ar, int mennyiseg, string marka, double suly, bool elerhetoe)
        {
            Id = id;
            TermekNev = termekNev;
            Leiras = leiras;
            Ar = ar;
            Mennyiseg = mennyiseg;
            Marka = marka;
            Suly = suly;
            Elerhetoe = elerhetoe;
        }
    }
}
