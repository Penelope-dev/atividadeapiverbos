using aula_50___09.___atividade_api_verbos.models;
using Microsoft.AspNetCore.Mvc;

namespace aula_50___09.___atividade_api_verbos.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class FuncionarioController : ControllerBase
    {

        [HttpPost]
        public IActionResult Post([FromBody] Funcionario novoFuncionario)
        {
            return Ok($"Funcionario {novoFuncionario.Nome} cadastrado com sucesso!");
        }
    }
}