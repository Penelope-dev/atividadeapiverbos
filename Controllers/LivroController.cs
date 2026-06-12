using aula_50___09.___atividade_api_verbos.models;
using Microsoft.AspNetCore.Mvc;

namespace aula_50___09.___atividade_api_verbos.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class LivroController : ControllerBase
    {
        private static List<Livro> livros = new List<Livro>()
        {
            new Livro
            {
                Id = 1,
                Titulo = "Dom Casmurro",
                Autor = "Machado de Assis",
            },
            new Livro
            {
                Id = 2,
                Titulo = "O Pequeno Príncipe",
                Autor = "Antoine de Saint-Exupéry",
            },
        };


        // Questao 11 - post
        [HttpPost]
        public IActionResult Post([FromBody] Livro novoLivro)
        {
            novoLivro.Id = livros.Count + 1;
            livros.Add(novoLivro);
            return CreatedAtAction(nameof(ObterListaLivros), new { id = novoLivro.Id }, novoLivro);
        }

        // Questao 28 
        // get
        [HttpGet("ObterListaLivros")]
        public IActionResult ObterListaLivros()
        {
            return Ok(livros);
        }

        // get(id)
        [HttpGet("BuscarLivro/{id}")]
        public IActionResult BuscarLivro(int id)
        {
            var livro = livros.FirstOrDefault(l => l.Id == id);
            return livro is null ? NotFound($"livro com id {id} nao encontrado") : Ok(livro);
        }

        // put
        [HttpPut("EditarLivro/{id}")]
        public IActionResult EditarLivro(int id, [FromBody] Livro livroEditado)
        {
            var livro = livros.FirstOrDefault(l => l.Id == id);
            if (livro is null)
            {
                return NotFound("livro não encontrado");
            }
            livro.Titulo = livroEditado.Titulo;
            livro.Autor = livroEditado.Autor;
            return Ok(livro);
        }

        // delete
        [HttpDelete("RemoverLivro/{id}")]
        public IActionResult RemoverLivro(int id)
        {
            var livro = livros.FirstOrDefault(l => l.Id == id);
            if (livro is null)
            {
                return NotFound("livro nao encontrado");
            }
            livros.Remove(livro);
            return NoContent();
        }

    }
}