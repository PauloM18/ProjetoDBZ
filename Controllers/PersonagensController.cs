using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProjetoDBZ.Data;
using ProjetoDBZ.Models;

namespace ProjetoDBZ.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PersonagensController : ControllerBase
    {
        private readonly Data.AppDbContext _appDbcontext;

        public PersonagensController(AppDbContext appDbcontext)
        {
            _appDbcontext = appDbcontext;
        }

        [HttpPost]
        public async Task<IActionResult> AddPersonagem([FromBody]Personagem personagem)
        {
            if(!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            _appDbcontext.DBZ.Add(personagem);
            await _appDbcontext.SaveChangesAsync();
            return Created("Personagem adicionado com sucesso!", personagem);
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Personagem>>> GetPersongem()
        {
            var personagens = await _appDbcontext.DBZ.ToListAsync();
            return Ok(personagens);
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<Personagem>> GetPersonagemById(int id)
        {
            var personagem = await _appDbcontext.DBZ.FindAsync(id);
            if (personagem == null)
            {
                return NotFound("Personagem não encotrado!");
            }
            return Ok(personagem);
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdatePersonagem(int id, [FromBody] Personagem personagemAtualizado)
        {
            var personagemExistente = await _appDbcontext.DBZ.FindAsync(id);
            if (personagemExistente == null)
            {
                return NotFound("Personagem não encontrado!");
            }
            _appDbcontext.Entry(personagemExistente).CurrentValues.SetValues(personagemAtualizado);
            await _appDbcontext.SaveChangesAsync();
            return StatusCode(201, personagemExistente);
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePersonagem(int id)
        {
            var personagem = await _appDbcontext.DBZ.FindAsync(id);
            if (personagem == null)
            {
                return NotFound("Personagem não encontrado!");
            }
            _appDbcontext.DBZ.Remove(personagem);
            await _appDbcontext.SaveChangesAsync();
            return Ok("Personagem deletado com sucesso!");
        }
    }
}