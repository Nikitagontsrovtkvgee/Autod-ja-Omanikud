using AutoServiceApp.Models;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AutodJaOmanikud.Models
{
    public class Car
    {
        public int Id { get; set; }
        [Required]
        public string Mark { get; set; }
        public string Mudel { get; set; }
        public string RegistreerimisNumber { get; set; }
        public int OwnerId { get; set; }
        public virtual Owner Omanik { get; set; }
        public virtual ICollection<CarService> Hooldused { get; set; }
    }
}