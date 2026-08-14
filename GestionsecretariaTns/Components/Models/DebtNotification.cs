namespace GestionsecretariaTns.Models
{
    public class DebtNotification
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty; // Urugero: "Dette en Retard"
        public string Message { get; set; } = string.Empty; // Urugero: "Thierry afise ideni rya 15,000 FBU ryamaze iminsi 35"
        public DateTime CreatedAt { get; set; } = DateTime.Now; // Umuryango notification iziriyeho
        public bool IsRead { get; set; } = false; // Ngo kumenya niba wamaze kuyisoma cyangwa niba ikiri nshasha
        public NotificationType Type { get; set; } // Ubwoko bwayo
    }

    // Amoko yose 6 wasabye neza na neza:
    public enum NotificationType
    {
        DettePlus30Jours,     // Ideni lirengeje iminsi 30
        ResteSuperieur10k,    // Umukiriya afise reste isubira inyuma isumba 10,000 FBU
        EcheanceAujourdhui,   // Ideni rigeze kwishurwa uyu musi
        DetteEnRetard,        // Ideni ryatevye kwishurwa (ryararengeje umusi w'échéance)
        PaiementRecu,         // Amafaranga (Paiement) yakiriwe neza
        DetteSoldee          // Ideni ryarangiye neza (Reste = 0)
    }
}