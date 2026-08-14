using GestionsecretariaTns.Data;
using GestionsecretariaTns.Models;
using Microsoft.EntityFrameworkCore;

namespace GestionsecretariaTns.Services
{
    public class PaiementDetteService
    {
        private readonly ApplicationDbContext _context;

        public PaiementDetteService(ApplicationDbContext context)
        {
            _context = context;
        }

        // Liste de tous les paiements
        public async Task<List<PaiementDette>> GetAllAsync()
        {
            return await _context.PaiementDettes
                .Include(p => p.Dette)
                    .ThenInclude(d => d.Client)
                .Include(p => p.Dette)
                    .ThenInclude(d => d.Service)
                .Include(p => p.User)
                .OrderByDescending(p => p.DatePaiement)
                .ToListAsync();
        }

        // Rechercher un paiement
        public async Task<PaiementDette?> GetByIdAsync(int id)
        {
            return await _context.PaiementDettes
                .Include(p => p.Dette)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        // Total payé pour une dette
        public async Task<decimal> GetTotalPayeAsync(int detteId)
        {
            return await _context.PaiementDettes
                .Where(p => p.DetteId == detteId)
                .SumAsync(p => p.Montant);
        }

        // Calcul du reste à payer
        public async Task<decimal> GetResteAsync(int detteId)
        {
            var dette = await _context.Dettes.FindAsync(detteId);

            if (dette == null)
                return 0;

            return dette.ResteAPayer;
        }
        public async Task<bool> AddAsync(PaiementDette paiement, string utilisateur)
        {
            var dette = await _context.Dettes
       .FirstOrDefaultAsync(d => d.Id == paiement.DetteId);

            if (dette == null)
                return false;

            if (dette.ResteAPayer <= 0)
                return false;

            var ancienReste = dette.ResteAPayer;

            // Ntukemere kwishyura 0 canke moins
            if (paiement.Montant <= 0)
                return false;

            // Ntukemere kwishyura birenze amafaranga asigaye
            if (paiement.Montant > dette.ResteAPayer)
                return false;

            // Enregistrer paiement
            paiement.DatePaiement = DateTime.Now;

            _context.PaiementDettes.Add(paiement);

            // Mise à jour de la dette
            dette.MontantPaye += paiement.Montant;
            dette.ResteAPayer -= paiement.Montant;

            if (dette.ResteAPayer <= 0)
            {
                dette.ResteAPayer = 0;
                dette.Statut = "Soldé";
            }
            else if (dette.MontantPaye > 0)
            {
                dette.Statut = "Partiellement payé";
            }
            else
            {
                dette.Statut = "Non payé";
            }

            // Historique
            var historique = new HistoriquePaiementDette
            {
                PaiementDette = paiement,
                DetteId = dette.Id,
                Action = "Paiement",
                Montant = paiement.Montant,
                AncienReste = ancienReste,
                NouveauReste = dette.ResteAPayer,
                DateAction = DateTime.Now,
                Utilisateur = utilisateur,
                Observation = paiement.Observation
            };

            _context.HistoriquePaiementDettes.Add(historique);

            await _context.SaveChangesAsync();

            return true;
        }
        public async Task<List<PaiementDette>> GetByDetteAsync(int detteId)
        {
            return await _context.PaiementDettes
                .Include(p => p.User)
                .Where(p => p.DetteId == detteId)
                .OrderBy(p => p.DatePaiement)
                .ToListAsync();
        }
    }
}