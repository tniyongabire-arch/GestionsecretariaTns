using Microsoft.EntityFrameworkCore;
using GestionsecretariaTns.Data;
using GestionsecretariaTns.Models;

namespace GestionsecretariaTns.Services
{
    public class ClientService
    {
        private readonly ApplicationDbContext _context;

        public ClientService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<bool> AddClient(Client client)
        {
            var existe = await _context.Clients
                .AnyAsync(c => c.NIF == client.NIF);

            if (existe)
                return false;

            _context.Clients.Add(client);
            await _context.SaveChangesAsync();

            return true;
        }
        public async Task DeleteClientAsync(int id)
        {
            var client = await _context.Clients.FindAsync(id);

            if (client == null)
                return;

            _context.Clients.Remove(client);
            await _context.SaveChangesAsync();
        }
        public async Task<Client?> GetClientByIdAsync(int id)
        {
            return await _context.Clients
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task UpdateClientAsync(Client client)
        {
            var ancien = await _context.Clients.FindAsync(client.Id);

            if (ancien == null)
                return;

            ancien.Nom = client.Nom;
            ancien.Prenom = client.Prenom;
            ancien.Telephone = client.Telephone;
            ancien.NIF = client.NIF;
            ancien.Adresse = client.Adresse;

            await _context.SaveChangesAsync();
        }
        public async Task<List<Client>> GetAllClientsAsync()
        {
            return await _context.Clients
                .OrderByDescending(c => c.Id)
                .ToListAsync();
        }
    }
}