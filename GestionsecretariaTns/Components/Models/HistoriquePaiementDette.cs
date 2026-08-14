using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionsecretariaTns.Models
{
    public class HistoriquePaiementDette
    {
        public int Id { get; set; }

        [Required]
        public int PaiementDetteId { get; set; }

        [ForeignKey(nameof(PaiementDetteId))]
        public PaiementDette? PaiementDette { get; set; }

        [Required]
        public int DetteId { get; set; }

        [ForeignKey(nameof(DetteId))]
        public Dette? Dette { get; set; }

        [Required]
        [StringLength(50)]
        public string Action { get; set; } = string.Empty;

        [Column(TypeName = "decimal(18,2)")]
        public decimal Montant { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal AncienReste { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal NouveauReste { get; set; }

        public DateTime DateAction { get; set; } = DateTime.Now;

        [StringLength(100)]
        public string? Utilisateur { get; set; }

        [StringLength(300)]
        public string? Observation { get; set; }
    }
}