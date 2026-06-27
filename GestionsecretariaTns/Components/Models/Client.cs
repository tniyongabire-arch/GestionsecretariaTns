using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace GestionsecretariaTns.Models
{
    [Index(nameof(NIF), IsUnique = true)]
    public class Client
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Nom { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string Prenom { get; set; } = string.Empty;

        [Required]
        [MaxLength(20)]
        public string Telephone { get; set; } = string.Empty;

        [Required]
        [MaxLength(30)]
        public string NIF { get; set; } = string.Empty;

        [Required]
        [MaxLength(200)]
        public string Adresse { get; set; } = string.Empty;
    }
}