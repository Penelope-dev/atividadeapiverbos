using aula_50___09.___atividade_api_verbos.models;
using Microsoft.AspNetCore.Mvc;

namespace aula_50___09.___atividade_api_verbos.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class AlunoController : ControllerBase
    {
        private static List<Aluno> alunos = new List<Aluno>()
     {
         new Aluno
         {
             Id = 1,
             Nome = "Adilson",
             Turma = "303",
         },
         new Aluno
         {
             Id = 2,
             Nome = "Fernanda",
             Turma = "302",
         },
         new Aluno
         {
             Id = 3,
             Nome = "Paola",
             Turma = "304",
         },
     };

        [HttpGet("ObterAlunos")]
        public IActionResult ObterAlunos()
        {
            return Ok(alunos);
        }

        // Questao 4
        [HttpGet("BuscarID/{id}")]
        public IActionResult BuscarID(int id)
        {
            var aluno = alunos.FirstOrDefault(a => a.Id == id);
            return aluno is null ? NotFound("aluno não encontrado") : Ok(aluno);
        }

        // Questao 9
        [HttpPost]
        public IActionResult Post([FromBody] Aluno novoAluno)
        {
            novoAluno.Id = alunos.Count + 1;
            alunos.Add(novoAluno);
            return CreatedAtAction(nameof(BuscarID), new { id = novoAluno.Id }, novoAluno);
        }

        // Questao 16
        [HttpPut("AtualizarDados/{id}")]
        public IActionResult Atualizardados(int id, [FromBody] Aluno alunoAtualizado)
        {
            var aluno = alunos.FirstOrDefault(a => a.Id == id);
            if (aluno is null)
            {
                return NotFound("aluno não encontrado");
            }
            aluno.Id = alunoAtualizado.Id;
            aluno.Nome = alunoAtualizado.Nome;
            aluno.Turma = alunoAtualizado.Turma;
            return Ok(aluno);
        }

        // Questao 21
        [HttpDelete("DeletarAluno/{id}")]
        public IActionResult DeletarAluno(int id)
        {
            var aluno = alunos.FirstOrDefault(a => a.Id == id);
            if (aluno is null)
            {
                return NotFound("aluno removido");
            }
            alunos.Remove(aluno);
            return NoContent();
        }

        // Questao 23
        [HttpDelete("DeletarRegistrosAlunos")]

        public IActionResult DeletarRegistrosAlunos()
        {
            alunos.Clear();
            return NoContent();
        }

    }
}