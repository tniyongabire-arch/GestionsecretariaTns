using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionsecretariaTns.Models
{
    public class HistoriqueDette
    {
        [Key]
        public int Id { get; set; }

        public int DetteId { get; set; }

        public int ClientId { get; set; }

        public int ServiceId { get; set; }

        public string NomClient { get; set; } = string.Empty;

        public string NomService { get; set; } = string.Empty;

        public int Quantite { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal PrixUnitaire { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal PrixVente { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal PrixTotal { get; set; }

        public string? Description { get; set; }

        // Création | Modification | Suppression
        public string Action { get; set; } = string.Empty;

        public DateTime DateAction { get; set; } = DateTime.Now;

        public string Utilisateur { get; set; } = string.Empty;
    }
}