using System;

namespace AMBAR_DINER.Models
{
    public class Ambar
    {
        public int ID { get; set; }
        public int KATEGORIYAID { get; set; }
        public int FIRMAID { get; set; }
        public int VAHIDID { get; set; }
        public string BARKOD { get; set; }
        public string MEHSUL { get; set; }
        public decimal QIYMET { get; set; }
        public decimal MIQDAR { get; set; }
        public DateTime GIRISHTARIXI { get; set; }
        public DateTime BITMETARIXI { get; set; }
        public string STATUS { get; set; }
    }
}
