using GestionsecretariaTns.Data;
using GestionsecretariaTns.Models;
using Microsoft.EntityFrameworkCore;

namespace GestionsecretariaTns.Services
{
    public class ServiceService
    {
        private readonly ApplicationDbContext _context;

        public ServiceService(ApplicationDbContext context)
        {
            _context = context;
        }

        // Liste des services
        public async Task<List<Service>> GetAllAsync()
        {
            return await _context.Services
                .OrderByDescending(s => s.Id)
                .ToListAsync();
           
        }

        // Rechercher un service par Id
        public async Task<Service?> GetByIdAsync(int id)
        {
            return await _context.Services.FindAsync(id);
        }

        // Vérifier les doublons
        public async Task<bool> ExistsAsync(string nomService, int? id = null)
        {
            nomService = nomService.Trim().ToLower();

            return await _context.Services.AnyAsync(s =>
                s.NomService.ToLower() == nomService &&
                (!id.HasValue || s.Id != id.Value));
        }

        // Ajouter
        public async Task<bool> AddAsync(Service service)
        {
            if (await ExistsAsync(service.NomService))
                return false;

            _context.Services.Add(service);

            await _context.SaveChangesAsync();

            return true;
        }

        // Modifier
        public async Task<bool> UpdateAsync(Service service)
        {
            if (await ExistsAsync(service.NomService, service.Id))
                return false;

            var ancien = await _context.Services.FindAsync(service.Id);

            if (ancien == null)
                return false;

            ancien.NomService = service.NomService;
            ancien.Description = service.Description;
            ancien.Utilisateur = service.Utilisateur;
            ancien.DateModification = DateTime.Now;

            await _context.SaveChangesAsync();

            return true;
        }

        // Supprimer
        public async Task<bool> DeleteAsync(int id)
        {
            var service = await _context.Services.FindAsync(id);
            if (service == null) return false;

            try
            {
                _context.Services.Remove(service);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (DbUpdateException)
            {
                // Iyi error ivaho iyo hari "Foreign Key constraint" (amakuru afitanye isano)
                // Hano twanga gusiba kugira ngo tutangiza database
                return false;
            }
        }
        public async Task<List<Service>> GetAllServicesAsync()
        {
            return await _context.Services
                .OrderByDescending(s => s.Id)
                .ToListAsync();
        }
    }
}