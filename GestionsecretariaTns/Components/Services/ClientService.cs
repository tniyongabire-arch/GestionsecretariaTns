using GestionsecretariaTns.Data;
using GestionsecretariaTns.Models;
using Microsoft.EntityFrameworkCore;

namespace GestionsecretariaTns.Services
{
    public class ClientService
    {
        private readonly IDbContextFactory<ApplicationDbContext> _factory;

        public ClientService(IDbContextFactory<ApplicationDbContext> factory)
        {
            _factory = factory;
        }

        // ============================
        // LISTE DES CLIENTS
        // ============================

        public async Task<List<Client>> GetAllAsync()
        {
            await using var context = await _factory.CreateDbContextAsync();

            return await context.Clients
                .AsNoTracking()
                .OrderByDescending(c => c.Id)
                .ToListAsync();
        }

        public async Task<List<Client>> GetAllClientsAsync()
        {
            return await GetAllAsync();
        }

        // ============================
        // RECHERCHE PAR ID
        // ============================

        public async Task<Client?> GetByIdAsync(int id)
        {
            await using var context = await _factory.CreateDbContextAsync();

            return await context.Clients
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<Client?> GetClientByIdAsync(int id)
        {
            return await GetByIdAsync(id);
        }

        // ============================
        // VERIFIER NIF
        // ============================

        public async Task<bool> ExistsAsync(string nif, int? id = null)
        {
            await using var context = await _factory.CreateDbContextAsync();

            return await context.Clients.AnyAsync(c =>
                c.NIF == nif &&
                (!id.HasValue || c.Id != id.Value));
        }

        // ============================
        // AJOUT
        // ============================

        public async Task<bool> AddAsync(Client client)
        {
            await using var context = await _factory.CreateDbContextAsync();

            var existe = await context.Clients.AnyAsync(c => c.NIF == client.NIF);

            if (existe)
                return false;

            context.Clients.Add(client);
            await context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> AddClient(Client client)
        {
            return await AddAsync(client);
        }

        // ============================
        // MODIFICATION
        // ============================

        public async Task<bool> UpdateAsync(Client client)
        {
            await using var context = await _factory.CreateDbContextAsync();

            var existe = await context.Clients.AnyAsync(c =>
                c.NIF == client.NIF &&
                c.Id != client.Id);

            if (existe)
                return false;

            var ancien = await context.Clients.FindAsync(client.Id);

            if (ancien == null)
                return false;

            ancien.Nom = client.Nom;
            ancien.Prenom = client.Prenom;
            ancien.Telephone = client.Telephone;
            ancien.NIF = client.NIF;
            ancien.Adresse = client.Adresse;

            await context.SaveChangesAsync();

            return true;
        }

        public async Task UpdateClientAsync(Client client)
        {
            await UpdateAsync(client);
        }

        // ============================
        // SUPPRESSION
        // ============================
        public async Task DeleteAsync(int id)
        {
            await using var context = await _factory.CreateDbContextAsync();

            var client = await context.Clients.FindAsync(id);

            if (client == null)
                return;

            bool aDesDettes = await context.Dettes
                .AnyAsync(d => d.ClientId == id);

            if (aDesDettes)
                throw new Exception("Impossible de supprimer ce client car il possède des dettes enregistrées.");

            context.Clients.Remove(client);

            await context.SaveChangesAsync();
        }
        public async Task DeleteClientAsync(int id)
        {
            await DeleteAsync(id);
        }

        // ============================
        // RECHERCHE AUTOCOMPLETE
        // ============================

        public async Task<List<Client>> SearchAsync(string search)
        {
            await using var context = await _factory.CreateDbContextAsync();

            if (string.IsNullOrWhiteSpace(search))
                return new();

            search = search.Trim();

            return await context.Clients
                .AsNoTracking()
                .Where(c =>
                    c.Nom.Contains(search) ||
                    c.Prenom.Contains(search) ||
                    c.Telephone.Contains(search) ||
                    c.NIF.Contains(search))
                .OrderBy(c => c.Nom)
                .ThenBy(c => c.Prenom)
                .Take(10)
                .ToListAsync();
        }
    }
}