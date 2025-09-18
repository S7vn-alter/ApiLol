using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ApiLoL.Context;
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
        public async Task<IActionResult> Create([FromForm] Champ champ, IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest("É necessário enviar uma imagem.");
            }

            // Pasta para salvar imagens
            var folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images");
            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }

            // Nome único para o arquivo
            var fileName = $"{Guid.NewGuid()}_{file.FileName}";
            var filePath = Path.Combine(folderPath, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            // Define o caminho da imagem no champ
            champ.ImageChamp = $"/images/{fileName}";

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

            champBanco.SkillQ = champ.SkillQ;
            champBanco.SkillW = champ.SkillW;
            champBanco.SkillE = champ.SkillE;
            champBanco.SkillR = champ.SkillR;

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

        [HttpPost("upload/{id}")]

        public async Task<IActionResult> UplooadImage(int id, IFormFile file)
        {
            var champBanco = _context.Champs.Find(id);

            if (champBanco == null)
            {
                return NotFound("Nenhum campeão encontrado");
            }

            if (file == null || file.Length == 0)
            {
                return BadRequest("Nenhum arquivo enviado");
            }

            var folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images");

            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }

            var fileName = $"{Guid.NewGuid()}_{file.FileName}";
            var filePath = Path.Combine(folderPath, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            champBanco.ImageChamp = $"/images/{fileName}";
            _context.Champs.Update(champBanco);
            _context.SaveChanges();


            return Ok(new
            {
                message = "Imagem enviada com sucesso",
                champId = champBanco.Id,
                imageUrl = champBanco.ImageChamp
            });
        }



    }
}