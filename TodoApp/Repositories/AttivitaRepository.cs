using Microsoft.EntityFrameworkCore;
using TodoApp.Data;
using TodoApp.Models;

namespace TodoApp.Repositories
{
    public class AttivitaRepository
    {
        private readonly AppDbContext _context;

        public AttivitaRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Attivita>> GetAllAsync()
        {
            return await _context.Attivita.ToListAsync();
        }

        public async Task<Attivita?> GetByIdAsync(int id)
        {
            return await _context.Attivita.FindAsync(id);
        }

        public async Task AddAsync(Attivita attivita)
        {
            _context.Attivita.Add(attivita);
            await _context.SaveChangesAsync();
        }

    
        public async Task DeleteAsync(int id)
        {
            var attivita = await _context.Attivita.FindAsync(id);
            if (attivita != null)
            {
                _context.Attivita.Remove(attivita);
                await _context.SaveChangesAsync();
            }
        }
    }
}