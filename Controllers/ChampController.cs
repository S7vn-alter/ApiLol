using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ApiLoL.Models;
using Microsoft.AspNetCore.Mvc;

namespace ApiLoL.Controllers
{
    [ApiController]
    [Route("Api/[Controller]")]

    public class ChampController : ControllerBase
    {
        private readonly MeuDbContext _context;

        public ChampController(MeuDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public IActionResult Create(Champ champ)
        {
            _context.Champs.Add(champ);
            _context.SaveChanges();

            return CreatedAtAction(
                nameof(ObterPorId),
                new { id = champ.Id },
                champ
            );
        }

        [HttpGet("{id}")]

        public IActionResult ObterPorId(int id)
        {
            var champ = _context.Champs.Find(id);

            if (champ == null)
            {
                return NotFound();
            }

            return Ok(champ);
        }

        [HttpGet("ObterPorNome/{nome}")]

        public IActionResult ObterPorNome(string nome)
        {
            var champs = _context.Champs
            .Where(x => x.Name.Contains(nome))
            .ToList();

            if (champs == null || champs.Count == 0)
            {
                return NotFound();
            }

            return Ok(champs);
        }

        [HttpGet("listarTodos")]

        public IActionResult ObterTodos()
        {
            var champs = _context.Champs.ToList();

            if (champs.Count == 0)
            {
                return NotFound("Nenhum Campeão encontrado");
            }

            return Ok(champs);
        }

        [HttpPut("{id}")]

        public IActionResult Atualizar(int id, Champ champ)
        {
            var champBanco = _context.Champs.Find(id);

            if (champBanco == null)
            {
                return NotFound("Nenhum campeão encontrado");
            }

            champBanco.Name = champ.Name;
            champBanco.Lane = champ.Lane;

            champBanco.Skills.SkillQ = champ.Skills.SkillQ;
            champBanco.Skills.SkillW = champ.Skills.SkillW;
            champBanco.Skills.SkillE = champ.Skills.SkillE;
            champBanco.Skills.SkillR = champ.Skills.SkillR;

            _context.Champs.Update(champBanco);
            _context.SaveChanges();

            return Ok(champBanco);

        }

        [HttpDelete("{id}")]
        public IActionResult Deletar(int id)
        {
            var champBanco = _context.Champs.Find(id);

            if (champBanco == null)
            {
                return NotFound("Nenhum campeão encontrado");
            }

            _context.Champs.Remove(champBanco);
            _context.SaveChanges();

            return NoContent();

        }

    }
}