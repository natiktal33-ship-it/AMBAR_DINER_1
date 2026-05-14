using System;

namespace AMBAR_DINER.Models
{
    public class Qazanc
    {
        public int Id { get; set; }
        public int FilialId { get; set; }
        public int MehsulId { get; set; }
        public decimal Miqdar { get; set; }
        public decimal AlisQiymeti { get; set; }
        public decimal SatisQiymeti { get; set; }
        public DateTime Tarix { get; set; }

        // Marja ТОЛЬКО для расчетов в коде, в БД это поле НЕ сохраняется
        public decimal Marja
        {
            get { return (SatisQiymeti - AlisQiymeti) * Miqdar; }
        }
    }
}