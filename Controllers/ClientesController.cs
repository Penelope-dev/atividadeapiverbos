using aula_50___09.___atividade_api_verbos.models;
using Microsoft.AspNetCore.Mvc;

namespace aula_50___09.___atividade_api_verbos.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ClientesController : ControllerBase
    {
        private static List<Clientes> clientes = new List<Clientes>()
        {
            new Clientes
            {
                Id = 1,
                Nome = "Pamela",
                Telefone = "(11) 92424-9219",
            },
            new Clientes
            {
                Id = 2,
                Nome = "Paola",
                Telefone = "(11) 91291-2252",
            },
            new Clientes
            {
                Id = 3,
                Nome = "Prisila",
                Telefone = "(11) 95454-9120",
            },

        };
        [HttpGet("Clientes")]

        public IActionResult Clientes()
        {
            return Ok(clientes);
        }

        // Questao 8
        [HttpPost]
        public IActionResult Post([FromBody] Clientes novoCliente)
        {
            novoCliente.Id = clientes.Count + 1;
            clientes.Add(novoCliente);
            return CreatedAtAction(nameof(Clientes), new { id = novoCliente.Id }, novoCliente);
        }

        // Questao 15
        [HttpPut("EditarCliente/{id}")]
        public IActionResult EditarCliente(int id, [FromBody] Clientes clienteEditado)
        {
            var cliente = clientes.FirstOrDefault(c => c.Id == id);
            if (cliente is null)
            {
                return NotFound("Cliente não encontrado");
            }
            cliente.Id = clienteEditado.Id;
            cliente.Nome = clienteEditado.Nome;
            cliente.Telefone = clienteEditado.Telefone;
            return Ok(cliente);
        }

        // Questao 17
        [HttpPut("AtualizarNome/{id}")]
        public IActionResult AtualizarNome(int id, [FromBody] Clientes clientesAtualizados)
        {
            var cliente = clientes.FirstOrDefault(c => c.Id == id);
            if(cliente is null)
            {
                return NotFound("cliente nao encontrado");
            }
            cliente.Nome = clientesAtualizados.Nome;
            return NoContent();
        }

        // Questao 20
        [HttpDelete("DeletarCliente/{id}")]
        public IActionResult DeletarCliente(int id)
        {
            var cliente = clientes.FirstOrDefault(c => c.Id == id);
            if(cliente is null)
            {
                return NotFound("cliente nao encontrado");
            }
            clientes.Remove(cliente);
            return NoContent();
        }

    }
}