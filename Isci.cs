using System;

namespace AMBAR_DINER.Models
{
    public class Isci
    {
        public int Id { get; set; }
        public string AdiSoyadi { get; set; }
        public DateTime? DogumTarixi { get; set; }
        public string Cins { get; set; }
        public string Unvan { get; set; }
        public string ElaqeNomresi { get; set; }
        public string IsSaatlari { get; set; }
        public string IsGunleri { get; set; }
        public decimal AldigiMaas { get; set; }
    }
}