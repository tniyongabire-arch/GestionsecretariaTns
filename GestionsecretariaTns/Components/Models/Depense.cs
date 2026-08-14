using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionsecretariaTns.Models
{
    public class Depense
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Igisobanuro kirakenewe.")]
        public string Motif { get; set; } = string.Empty;

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Montant { get; set; }

        public DateTime DateDepense { get; set; } = DateTime.Now;

        public string Categorie { get; set; } = "Général";

        public int? UserId { get; set; }
    }
}