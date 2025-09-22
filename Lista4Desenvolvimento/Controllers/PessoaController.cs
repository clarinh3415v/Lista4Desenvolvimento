using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using Lista4Desenvolvimento.Models;

namespace Lista4Desenvolvimento.Controllers
{
        [ApiController]
        [Route("api/[controller]")]
        public class PessoaController : ControllerBase
        {
            private static List<Pessoa> pessoas = new List<Pessoa>();

          //LETRA A - ADICIONAR PESSOA
            [HttpPost("adicionar")]
            public IActionResult AdicionarPessoa([FromBody] Pessoa pessoa)
            {
                pessoas.Add(pessoa);
                return Ok("Pessoa adicionada com sucesso!");
            }


        //LETRA B - ATT DADOS PESSOA
        [HttpPut("atualizar/{cpf}")]
            public IActionResult AtualizarPessoa(string cpf, [FromBody] Pessoa pessoaAtualizada)
            {
                var pessoa = pessoas.FirstOrDefault(p => p.Cpf == cpf);
                if (pessoa == null) return NotFound("Pessoa não encontrada!");

                pessoa.Nome = pessoaAtualizada.Nome;
                pessoa.Peso = pessoaAtualizada.Peso;
                pessoa.Altura = pessoaAtualizada.Altura;

                return Ok("Dados atualizados!");
            }


        //LETRA C - REMOVER PESSOA
        [HttpDelete("remover/{cpf}")]
            public IActionResult RemoverPessoa(string cpf)
            {
                var pessoa = pessoas.FirstOrDefault(p => p.Cpf == cpf);
                if (pessoa == null) return NotFound("Pessoa não encontrada!");

                pessoas.Remove(pessoa);
                return Ok("Pessoa removida com sucesso!");
            }


        //LETRA D - BUSCAR TDS AS PESSOAS
        [HttpGet("todas")]
            public IActionResult BuscarTodas()
            {
                return Ok(pessoas);
            }


        //LETRA E - BUSCAR POR CPF
        [HttpGet("buscar/{cpf}")]
            public IActionResult BuscarPorCpf(string cpf)
            {
                var pessoa = pessoas.FirstOrDefault(p => p.Cpf == cpf);
                if (pessoa == null) return NotFound("Pessoa não encontrada!");
                return Ok(pessoa);
            }


        //LETRA F - Buscar todas as pessoas que estão com IMC bom entre 18 e 24.
        [HttpGet("imc-bom")]
            public IActionResult BuscarPorIMC()
            {
                var resultado = pessoas.Where(p => p.CalcularIMC() >= 18 && p.CalcularIMC() <= 24).ToList();
                return Ok(resultado);
            }

        //LETRA G - BUSCAR POR NOME
        [HttpGet("buscar-nome/{nome}")]
            public IActionResult BuscarPorNome(string nome)
            {
                var resultado = pessoas.Where(p => p.Nome.ToLower().Contains(nome.ToLower())).ToList();
                return Ok(resultado);
            }
        }
    }

