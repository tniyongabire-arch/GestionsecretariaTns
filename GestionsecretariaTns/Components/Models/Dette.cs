using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionsecretariaTns.Models
{
    public class Dette
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Le client est obligatoire.")]
        public int ClientId { get; set; }

        [Required(ErrorMessage = "Le service est obligatoire.")]
        public int ServiceId { get; set; }

        [Required(ErrorMessage = "La quantité est obligatoire.")]
        [Range(1, int.MaxValue, ErrorMessage = "La quantité doit être supérieure à 0.")]
        public int Quantite  { get; set; }

        [Required(ErrorMessage = "Le prix unitaire est obligatoire.")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal PrixUnitaire { get; set; }

        [Required(ErrorMessage = "Le prix de vente est obligatoire.")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal PrixVente { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal PrixTotal { get; set; }
        [Column(TypeName = "decimal(18,2)")]
        public decimal MontantPaye { get; set; } = 0;

        [Column(TypeName = "decimal(18,2)")]
        public decimal ResteAPayer { get; set; } = 0;

        [StringLength(30)]
        public string Statut { get; set; } = "Non payé";
        // Facultatif
        public string? Description { get; set; }

        public DateTime DateDette { get; set; } = DateTime.Now;

        public string? Utilisateur { get; set; }

        // Relations
        public Client? Client { get; set; }

        public Service? Service { get; set; }
    }
}