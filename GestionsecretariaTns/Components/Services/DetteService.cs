using GestionsecretariaTns.Data;
using GestionsecretariaTns.Models;
using Microsoft.EntityFrameworkCore;

namespace GestionsecretariaTns.Services
{
    public class DetteService
    {
        private readonly ApplicationDbContext _context;

        public DetteService(ApplicationDbContext context)
        {
            _context = context;
        }

        // Liste des dettes
        public async Task<List<Dette>> GetAllAsync()
        {
            return await _context.Dettes
                .Include(d => d.Client)
                .Include(d => d.Service)
                .OrderByDescending(d => d.Id)
                .ToListAsync();
        }

        // Rechercher par Id
        public async Task<Dette?> GetByIdAsync(int id)
        {
            var dette = await _context.Dettes
                .Include(d => d.Client)
                .Include(d => d.Service)
                .FirstOrDefaultAsync(d => d.Id == id);

            if (dette == null)
                return null;

            var totalPaye = await _context.PaiementDettes
                .Where(p => p.DetteId == dette.Id)
                .SumAsync(p => (decimal?)p.Montant) ?? 0;

            dette.MontantPaye = totalPaye;
            dette.ResteAPayer = dette.PrixTotal - totalPaye;

            if (dette.ResteAPayer <= 0)
                dette.Statut = "Soldé";
            else if (totalPaye > 0)
                dette.Statut = "Partiellement payé";
            else
                dette.Statut = "Non payé";

            return dette;
        }

        // Ajouter une dette
        public async Task AddAsync(Dette dette)
        {
            // Calcul du prix total
            dette.PrixTotal = dette.Quantite * dette.PrixUnitaire;

            // Initialisation de la dette
            dette.MontantPaye = 0;
            dette.ResteAPayer = dette.PrixTotal;
            dette.Statut = "Non payé";

            // Enregistrement
            _context.Dettes.Add(dette);

            await _context.SaveChangesAsync();

            // Historique
            await AjouterHistoriqueAsync(dette, "Création");
        }
        // Modifier une dette
        public async Task UpdateAsync(Dette dette)
        {
            var existing = await _context.Dettes
                .Include(d => d.Client)
                .Include(d => d.Service)
                .FirstOrDefaultAsync(d => d.Id == dette.Id);

            if (existing == null)
                return;

            existing.ClientId = dette.ClientId;
            existing.ServiceId = dette.ServiceId;
            existing.Quantite = dette.Quantite;
            existing.PrixUnitaire = dette.PrixUnitaire;
            existing.PrixVente = dette.PrixVente;
            existing.Description = dette.Description;
            existing.Utilisateur = dette.Utilisateur;
            existing.PrixTotal = existing.Quantite * existing.PrixUnitaire;

            await _context.SaveChangesAsync();

            await AjouterHistoriqueAsync(existing, "Modification");
        }

        // Supprimer une dette
        public async Task DeleteAsync(int id)
        {
            var dette = await _context.Dettes
                .FirstOrDefaultAsync(d => d.Id == id);

            if (dette == null)
                return;

            // Paiements de cette dette
            var paiements = await _context.PaiementDettes
                .Where(p => p.DetteId == id)
                .ToListAsync();

            if (paiements.Any())
            {
                var paiementIds = paiements.Select(p => p.Id).ToList();

                // Historique des paiements
                var historiquesPaiements = await _context.HistoriquePaiementDettes
                    .Where(h => paiementIds.Contains(h.PaiementDetteId))
                    .ToListAsync();

                _context.HistoriquePaiementDettes.RemoveRange(historiquesPaiements);

                // Paiements
                _context.PaiementDettes.RemoveRange(paiements);
            }

            // Historique de la dette
            var historiquesDettes = await _context.HistoriqueDettes
                .Where(h => h.DetteId == id)
                .ToListAsync();

            _context.HistoriqueDettes.RemoveRange(historiquesDettes);

            // Dette
            _context.Dettes.Remove(dette);

            await _context.SaveChangesAsync();
        }
        // Historique automatique
        private async Task AjouterHistoriqueAsync(Dette dette, string action)
        {
            var historique = new HistoriqueDette
            {
                DetteId = dette.Id,
                ClientId = dette.ClientId,
                ServiceId = dette.ServiceId,
                NomClient = dette.Client == null ? "" : $"{dette.Client.Nom} {dette.Client.Prenom}",
                NomService = dette.Service?.NomService ?? "",
                Quantite = dette.Quantite,
                PrixUnitaire = dette.PrixUnitaire,
                PrixVente = dette.PrixVente,
                PrixTotal = dette.PrixTotal,
                Description = dette.Description,
                Action = action,
                DateAction = DateTime.Now,
                Utilisateur = dette.Utilisateur ?? ""
            };

            _context.HistoriqueDettes.Add(historique);

            await _context.SaveChangesAsync();
        }
public async Task<List<Dette>> SearchAsync(string search)
{
    var query = _context.Dettes
        .Include(d => d.Client)
        .Include(d => d.Service)
        .AsQueryable();

    if (!string.IsNullOrWhiteSpace(search))
    {
        search = search.Trim();

        query = query.Where(d =>
            d.Client.Nom.Contains(search) ||
            d.Client.Prenom.Contains(search) ||
            d.Service.NomService.Contains(search));
    }

    return await query
        .OrderByDescending(d => d.DateDette)
        .Take(100)
        .ToListAsync();
}
        public async Task<List<Dette>> GetByClientAsync(int clientId)
        {
            var dettes = await _context.Dettes
                .Include(d => d.Client)
                .Include(d => d.Service)
                .Where(d => d.ClientId == clientId)
                .OrderByDescending(d => d.DateDette)
                .ToListAsync();

            foreach (var dette in dettes)
            {
                var totalPaye = await _context.PaiementDettes
                    .Where(p => p.DetteId == dette.Id)
                    .SumAsync(p => (decimal?)p.Montant) ?? 0;

                dette.MontantPaye = totalPaye;
                dette.ResteAPayer = dette.PrixTotal - totalPaye;

                if (dette.ResteAPayer <= 0)
                    dette.Statut = "Soldé";
                else if (totalPaye > 0)
                    dette.Statut = "Partiellement payé";
                else
                    dette.Statut = "Non payé";
            }

            return dettes;
        }
    }
}