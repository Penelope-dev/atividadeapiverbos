using aula_50___09.___atividade_api_verbos.models;
using Microsoft.AspNetCore.Mvc;

namespace aula_50___09.___atividade_api_verbos.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ProdutosController : ControllerBase
    {
        private static List<Produtos> produtos = new List<Produtos>()
        {
            new Produtos {
            Id = 1,
            Nome = "Mouse",
            Preco = 30,
            QntdEstoque = 36,
            },
            new Produtos
            {
                Id = 2,
                Nome = "PC",
                Preco = 3200,
                QntdEstoque = 60,
            },
            new Produtos
            {
                Id = 3,
                Nome = "Monitor",
                Preco = 350,
                QntdEstoque = 5,
            },
        };

        [HttpGet("ObterListaProdutos")]

        public IActionResult ObterListaProdutos()
        {
            return Ok(produtos);
        }

        // Questao 2
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var produto = produtos.FirstOrDefault(p => p.Id == id);
            return produto is null ? NotFound($"Produto com ID {id} nao encontrado") : Ok(produto);
        }

        // Questao 5
        [HttpGet("PrecoMaior/{preco}")]
        public IActionResult PrecoMaior(int preco)
        {
            var produtosFiltrados = produtos.Where(p => p.Preco > preco);
            if (!produtosFiltrados.Any())
            {
                return NotFound($"nenhum produto maior que R${preco},00 encontrado");
            }
            return Ok(produtosFiltrados);
        }

        // Questao 6
        [HttpGet("BuscarNome/{nome}")]
        public IActionResult BuscarNome(string nome)
        {
            var produto = produtos.FirstOrDefault(p => p.Nome == nome);
            return produto is null ? NotFound($"nenhum produto encontrado com o nome: {nome}") : Ok(produto);
        }

        // Questao 7
        [HttpPost]
        public IActionResult Post([FromBody] Produtos novoProduto)
        {
            novoProduto.Id = produtos.Count + 1;
            produtos.Add(novoProduto);
            return CreatedAtAction(nameof(GetById), new { id = novoProduto.Id }, novoProduto);
        }

        // Questao 13
        [HttpPut("AtualizarNome/{id}")]
        public IActionResult AtualizarNome(int id, [FromBody] Produtos produtosNomeAtualizados)
        {
            var produto = produtos.FirstOrDefault(p => p.Id == id);
            if (produto is null)
            {
                return NotFound("Produto não encontrado");
            }
            produto.Nome = produtosNomeAtualizados.Nome;
            return Ok(produto);
        }

        // Questao 14
        [HttpPut("AtualizarPreco/{id}")]
        public IActionResult AtualizarPreco(int id, [FromBody] Produtos produtosPrecoAtualizados)
        {
            var produto = produtos.FirstOrDefault(p => p.Id == id);
            if(produto is null)
            {
                return NotFound("Produto não encontrado");
            }
            produto.Preco = produtosPrecoAtualizados.Preco;
            return Ok(produto);
        }

        // Questao 18
        [HttpPut("AtualizarQntdEstoque/{id}")]
        public IActionResult AtualizarQntdEstoque(int id, [FromBody] Produtos produtosQntdEstoqueAtualizados)
        {
            var produto = produtos.FirstOrDefault(p => p.Id == id);
            if(produto is null)
            {
                return NotFound("produto não encontrado");
            }
            produto.QntdEstoque = produtosQntdEstoqueAtualizados.QntdEstoque;
            return Ok(produto);
        }

        // Questao 19
        [HttpDelete("DeletarId/{id}")]
        public IActionResult DeletarId(int id)
        {
            var produto = produtos.FirstOrDefault(p => p.Id == id);
            if(produto is null)
            {
                return NotFound("produto nao encontrado");
            }
            produtos.Remove(produto);
            return NoContent();
        }
    }
}