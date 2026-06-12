using aula_50___09.___atividade_api_verbos.models;
using Microsoft.AspNetCore.Mvc;

namespace aula_50___09.___atividade_api_verbos.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class JogosController : ControllerBase
    {
        private static List<Jogos> jogos = new List<Jogos>()
        {
            new Jogos
            {
                Id = 1,
                Nome = "Minecraft",
                Desenvolvedora = "Mojang",
                AnoLancamento = 2011,
            },
            new Jogos
            {
                Id = 2,
                Nome = "The Legend of Zelda: Breath of the Wild",
                Desenvolvedora = "Mintendo",
                AnoLancamento = 2017,
            },
        };

        // Questao 30
        // post
        [HttpPost]
        public IActionResult Post([FromBody] Jogos jogoNovo)
        {
            jogoNovo.Id = jogos.Count + 1;
            jogos.Add(jogoNovo);
            return CreatedAtAction(nameof(ObterListaJogos), new { id = jogoNovo }, jogoNovo);
        }

        // get
        [HttpGet("ObterListaJogos")]
        public IActionResult ObterListaJogos()
        {
            return Ok (jogos);
        }

        // get (id)
        [HttpGet("BuscarJogo/{id}")]
        public IActionResult BuscarJogo(int id)
        {
            var jogo = jogos.FirstOrDefault(j => j.Id == id);
            return jogo is null? NotFound($"jogo com id {id} nao encontrado") : Ok(jogo);
        }

        // put 
        [HttpPut("EditarJogo")]
        public IActionResult Put(int id, [FromBody] Jogos jogosEditados)
        {
            var jogo = jogos.FirstOrDefault(j => j.Id == id);
            if(jogo is null)
            {
                NotFound("jogo nao encontrado");
            }
            jogosEditados.Nome = jogosEditados.Nome;
            jogosEditados.Desenvolvedora = jogosEditados.Desenvolvedora;
            jogosEditados.AnoLancamento = jogosEditados.AnoLancamento;
            return Ok(jogo);
        }

        // delete
        [HttpDelete("RemoverJogo")]
        public IActionResult RemoverJogo(int id)
        {
            var jogo = jogos.FirstOrDefault(j => j.Id == id);
            if (jogo is null)
            {
                NotFound("jogo nao encontrado");
            }
            jogos.Remove(jogo);
            return NoContent();
        }

    }
}