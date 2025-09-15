using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;

namespace SeuProjeto.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PessoaController : ControllerBase
    {
        // Lista para armazenar as pessoas (simulando um banco de dados)
        private static List<Pessoa> pessoas = new List<Pessoa>();

        // a) Adicionar uma pessoa
        [HttpPost("adicionar")]
        public IActionResult Adicionar([FromBody] Pessoa novaPessoa)
        {
            if (pessoas.Any(p => p.Cpf == novaPessoa.Cpf))
                return BadRequest("Já existe uma pessoa com este CPF.");

            pessoas.Add(novaPessoa);
            return Ok("Pessoa adicionada com sucesso!");
        }

        // b) Atualizar dados de uma pessoa
        [HttpPut("atualizar/{cpf}")]
        public IActionResult Atualizar(string cpf, [FromBody] Pessoa pessoaAtualizada)
        {
            var pessoa = pessoas.FirstOrDefault(p => p.Cpf == cpf);
            if (pessoa == null)
                return NotFound("Pessoa não encontrada.");

            pessoa.Nome = pessoaAtualizada.Nome;
            pessoa.Peso = pessoaAtualizada.Peso;
            pessoa.Altura = pessoaAtualizada.Altura;

            return Ok("Pessoa atualizada com sucesso!");
        }

        // c) Remover uma pessoa
        [HttpDelete("remover/{cpf}")]
        public IActionResult Remover(string cpf)
        {
            var pessoa = pessoas.FirstOrDefault(p => p.Cpf == cpf);
            if (pessoa == null)
                return NotFound("Pessoa não encontrada.");

            pessoas.Remove(pessoa);
            return Ok("Pessoa removida com sucesso!");
        }

        // d) Buscar todas as pessoas
        [HttpGet("todas")]
        public IActionResult BuscarTodas()
        {
            return Ok(pessoas);
        }

        // e) Buscar uma pessoa específica informando o CPF
        [HttpGet("buscar/{cpf}")]
        public IActionResult BuscarPorCpf(string cpf)
        {
            var pessoa = pessoas.FirstOrDefault(p => p.Cpf == cpf);
            if (pessoa == null)
                return NotFound("Pessoa não encontrada.");
            return Ok(pessoa);
        }

        // f) Buscar todas as pessoas com IMC entre 18 e 24
        [HttpGet("imc-bom")]
        public IActionResult BuscarPorImc()
        {
            var resultado = pessoas.Where(p => p.Imc >= 18 && p.Imc <= 24).ToList();
            return Ok(resultado);
        }

        // g) Buscar por nome (contém texto informado)
        [HttpGet("buscar-nome/{nome}")]
        public IActionResult BuscarPorNome(string nome)
        {
            var resultado = pessoas
                .Where(p => p.Nome.Contains(nome, System.StringComparison.OrdinalIgnoreCase))
                .ToList();

            return Ok(resultado);
        }
    }
}
