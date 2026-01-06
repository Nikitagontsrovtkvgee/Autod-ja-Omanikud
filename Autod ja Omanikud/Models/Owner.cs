using AutoServiceApp.Models;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AutodJaOmanikud.Models
{
    public class Owner
    {
        public int Id { get; set; }
        [Required]
        public string TäisNimi { get; set; }
        public string Telefon { get; set; }
        public virtual ICollection<Car> Autod { get; set; }
    }
}