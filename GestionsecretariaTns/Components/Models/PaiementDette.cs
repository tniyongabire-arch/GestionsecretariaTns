using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionsecretariaTns.Models
{
    public class PaiementDette
    {
        public int Id { get; set; }

        [Required]
        public int DetteId { get; set; }

        [ForeignKey(nameof(DetteId))]
        public Dette? Dette { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Montant { get; set; }

        public DateTime DatePaiement { get; set; } = DateTime.Now;

        [StringLength(30)]
        public string ModePaiement { get; set; } = "Cash";

        [StringLength(100)]
        public string? Reference { get; set; }

        [StringLength(300)]
        public string? Observation { get; set; }

        // Numéro du reçu (izotuma facture iba unique)
        [StringLength(30)]
        public string NumeroRecu { get; set; } = "";

        // Code QR canke code de vérification
        [StringLength(100)]
        public string? CodeVerification { get; set; }

        public int UserId { get; set; }

        [ForeignKey(nameof(UserId))]
        public User? User { get; set; }
    }
}