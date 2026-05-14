using System;

namespace AMBAR_DINER.Models
{
    public class TransferModel

    {
        public int ID { get; set; }
        public int FilialId { get; set; }
        public int MehsulId { get; set; }
        public decimal Miqdar { get; set; }
        public decimal AlisQiymeti { get; set; }
        public decimal SatisQiymeti { get; set; }
        public DateTime Tarixi { get; set; }
        public decimal Mebleh { get; set; }
    }
}
