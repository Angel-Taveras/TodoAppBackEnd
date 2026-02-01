using Microsoft.AspNetCore.Mvc;
using TodoApp.Models;
using TodoApp.Service;

namespace TodoApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AttivitaController : ControllerBase
    {
        private readonly AttivitaService _attivitaService;

        public AttivitaController(AttivitaService attivitaService)
        {
            _attivitaService = attivitaService;
        }

        [HttpGet]
        public async Task<ActionResult<List<Attivita>>> Get()
        {
            var lista = await _attivitaService.GetAllAttivitaAsync();
            return Ok(lista);
        }

        [HttpPost]
        public async Task<ActionResult> Post([FromBody] Attivita attivita)
        {
            
            await _attivitaService.AddAttivitaAsync(attivita);
            return Ok(attivita);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            await _attivitaService.DeleteAttivitaAsync(id);
            return Ok();
        }
    }
}