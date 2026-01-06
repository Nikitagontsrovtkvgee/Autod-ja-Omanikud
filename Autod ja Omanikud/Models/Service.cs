using AutoServiceApp.Models;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AutodJaOmanikud.Models
{
    public class Service
    {
        public int Id { get; set; }
        [Required]
        public string Nimi { get; set; }
        public decimal Hind { get; set; }
        public virtual ICollection<CarService> Hooldused { get; set; }
    }
}