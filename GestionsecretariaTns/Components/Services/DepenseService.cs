using GestionsecretariaTns.Data; // Hindura niba namespace ya DB yawe itandukanye
using GestionsecretariaTns.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace GestionsecretariaTns.Services
{
    public class DepenseService
    {
        private readonly ApplicationDbContext _context;

        public DepenseService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Depense>> GetAllAsync()
        {
            return await _context.Depenses.OrderByDescending(d => d.DateDepense).ToListAsync();
        }

        public async Task<bool> AddAsync(Depense depense)
        {
            _context.Depenses.Add(depense);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var dep = await _context.Depenses.FindAsync(id);
            if (dep != null)
            {
                _context.Depenses.Remove(dep);
                return await _context.SaveChangesAsync() > 0;
            }
            return false;
        }

        // Kubona Total y'amafaranga yasohotse ku munsi runaka (Urugero: Uyu munsi)
        public async Task<decimal> GetTotalDepensesJourAsync(DateTime date)
        {
            return await _context.Depenses
                .Where(d => d.DateDepense.Date == date.Date)
                .SumAsync(d => (decimal?)d.Montant) ?? 0;
        }

        // Kubona Total y'amafaranga yinjiye (Paiements) ku munsi runaka
        public async Task<decimal> GetTotalRevenusJourAsync(DateTime date)
        {
            return await _context.PaiementDettes
                .Where(p => p.DatePaiement.Date == date.Date)
                .SumAsync(p => (decimal?)p.Montant) ?? 0;
        }
    }
}