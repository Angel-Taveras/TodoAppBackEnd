using TodoApp.Models;
using TodoApp.Repositories;

namespace TodoApp.Service
{
    public class AttivitaService
    {
        private readonly AttivitaRepository _repository;

        public AttivitaService(AttivitaRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<Attivita>> GetAllAttivitaAsync() => await _repository.GetAllAsync();

        public async Task<Attivita?> GetAttivitaByIdAsync(int id) => await _repository.GetByIdAsync(id);

        public async Task AddAttivitaAsync(Attivita attivita) => await _repository.AddAsync(attivita);

     
        public async Task DeleteAttivitaAsync(int id) => await _repository.DeleteAsync(id);
    }
}