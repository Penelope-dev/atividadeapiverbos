using aula_50___09.___atividade_api_verbos.models;
using Microsoft.AspNetCore.Mvc;

namespace aula_50___09.___atividade_api_verbos.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class FilmeController : ControllerBase
    {
        private static List<Filme> filmes = new List<Filme>()
      {
          new Filme
          {
              Id = 1,
              Titulo = "A Paixão de Cristo",
              Diretor = "Mel Gibson",
          },
          new Filme
          {
              Id = 2,
              Titulo = "Quarto de Guerra",
              Diretor = "Alex Kendrick",
          },
      };
        // Questao 24
        [HttpGet("ObterListaFilmes")]
        public IActionResult ObterListarFilmes()
        {
            return Ok(filmes);
        }

        // Questao 25
        [HttpPost]
        public IActionResult Post([FromBody] Filme novoFilme)
        {
            novoFilme.Id = filmes.Count + 1;
            filmes.Add(novoFilme);
            return CreatedAtAction(nameof(ObterListarFilmes), new { id = novoFilme.Id }, novoFilme);
        }

        // Questao 26
        [HttpPut("EditarFilme/{id}")]
        public IActionResult EditarFilme(int id, [FromBody] Filme filmeEditado)
        {
            var filme = filmes.FirstOrDefault(f => f.Id == id);
            if (filme is null)
            {
                return NotFound("filme nao encontrado");
            }
            filme.Titulo = filmeEditado.Titulo;
            filme.Diretor = filmeEditado.Diretor;
            return Ok(filme);
        }

        // Questao 27
        [HttpDelete("RemoverFilme/{id}")]
        public IActionResult RemoverFilme(int id)
        {
            var filme = filmes.FirstOrDefault(f => f.Id == id);
            if (filme is null)
            {
                NotFound("filme nao encontrado");
            }
            filmes.Remove(filme);
            return NoContent();
        }

    }
}