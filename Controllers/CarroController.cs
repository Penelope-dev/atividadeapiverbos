using aula_50___09.___atividade_api_verbos.models;
using Microsoft.AspNetCore.Mvc;

namespace aula_50___09.___atividade_api_verbos.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class CarroController : ControllerBase
    {
        private static List<Carro> carros = new List<Carro>()
        {
            new Carro
            {
                Id = 1,
                Marca = "Chevrolet",
                Modelo = "Onix",
                Ano = 2022,
            },
            new Carro
            {
                Id = 2,
                Marca = "Toyota",
                Modelo = "Corolla",
                Ano = 2023,
            },
            new Carro
            {
                Id = 3,
                Marca = "Hyundai",
                Modelo = "HB20",
                Ano = 2021,
            },
        };

        // Questao 29 
        // post
        [HttpPost]
        public IActionResult Post([FromBody] Carro carroNovo)
        {
            carroNovo.Id = carros.Count + 1;
            carros.Add(carroNovo);
            return CreatedAtAction(nameof(ObterListaCarros), new { id = carroNovo }, carroNovo);
        }

        // get
        [HttpGet("ObterListaCarros")]
        public IActionResult ObterListaCarros()
        {
            return Ok(carros);
        }

        // get(id)
        [HttpGet("BuscarCarro/{id}")]
        public IActionResult BuscarCarro(int id)
        {
            var carro = carros.FirstOrDefault(c => c.Id == id);
            return carro is null? NotFound($"carro com id {id} nao encontrado") : Ok(carro);
        }

        // put 
        [HttpPut("EditarCarro/{id}")]
        public IActionResult EditarCarro(int id, [FromBody] Carro carroEditado)
        {
            var carro = carros.FirstOrDefault(c => c.Id == id);
            if (carro is null)
            {
                return NotFound("carro não encontrado");
            }
            carroEditado.Marca = carroEditado.Marca;
            carroEditado.Modelo = carroEditado.Modelo;
            carroEditado.Ano = carroEditado.Ano;
            return Ok(carro);
        }

        // delete
        [HttpDelete("RemoverCarro/{id}")]
        public IActionResult RemoverCarro(int id)
        {
            var carro = carros.FirstOrDefault(c => c.Id == id);
            if (carro is null)
            {
                return NotFound("carro não encontrado");
            }
            carros.Remove(carro);
            return NoContent();
        }
    }
}