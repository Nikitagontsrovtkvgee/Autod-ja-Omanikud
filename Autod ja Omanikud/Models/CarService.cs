using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AutodJaOmanikud.Models
{
    public class CarService
    {
        [Key, Column(Order = 0)]
        public int CarId { get; set; }
        public virtual Car Auto { get; set; }

        [Key, Column(Order = 1)]
        public int ServiceId { get; set; }
        public virtual Service Teenus { get; set; }

        public DateTime HoolduseKuupäev { get; set; }
        public int Läbisõit { get; set; }
    }
}