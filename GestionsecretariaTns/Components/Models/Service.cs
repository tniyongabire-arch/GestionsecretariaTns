using System.ComponentModel.DataAnnotations;

namespace GestionsecretariaTns.Models
{
    public class Service
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Le nom du service est obligatoire.")]
        [StringLength(100)]
        public string NomService { get; set; } = string.Empty;

        [StringLength(250)]
        public string? Description { get; set; }

        public string Utilisateur { get; set; } = string.Empty;

        public DateTime DateCreation { get; set; } = DateTime.Now;

        public DateTime? DateModification { get; set; }
    }
}