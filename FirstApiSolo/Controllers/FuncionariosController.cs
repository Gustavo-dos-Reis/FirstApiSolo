using FirstApiSolo.DTO;
using FirstApiSolo.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace FirstApiSolo.Service.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FuncionariosController : ControllerBase
    {
        private IFuncionarioService _funcionarioService;
        public FuncionariosController(IFuncionarioService funcionarioService)
        {
            _funcionarioService = funcionarioService;
        }

        [HttpGet]
        public async Task<ActionResult<IAsyncEnumerable<Funcionario>>> GetFuncionarios()
        {
            try
            {
                var funcionarios = await _funcionarioService.GetFuncionarios();

                return Ok(funcionarios);
            }
            catch
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    "Erro ao tentar obter os funcionários do banco de dados");
            }
        }
        [HttpGet("FuncionariosPorNome")]
        public async Task<ActionResult<IAsyncEnumerable<Funcionario>>> GetPorNome([FromQuery] FuncionarioQuery query)
        {
            try
            {
                var funcionarios = await _funcionarioService.GetFuncionarioByNome(query);
                if (!funcionarios.Any())
                    return NotFound($"Nenhum funcionário encontrado com o nome {query.Nome}.");
                return Ok(funcionarios);
            }
            catch
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    $"Erro ao tentar obter o funcionário {query.Nome} do banco de dados");
            }
        }

        [HttpGet("{id:int}", Name="GetFuncionario")]
        public async Task<ActionResult<Funcionario>> GetFuncionario(int id)
        {
            try
            {
                var funcionario = await _funcionarioService.GetFuncionario(id);
                if (funcionario == null)
                    return NotFound($"Nenhum funcionário encontrado com o id {id}.");
                return Ok(funcionario);
            }
            catch
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    "Erro ao tentar obter o funcionário do banco de dados");
            }
        }

        [HttpPost]
        public async Task<ActionResult> CreateFuncionario(Funcionario funcionario)
        {
            try
            {
                await _funcionarioService.CreateFuncionario(funcionario);
                return CreatedAtRoute(nameof(GetFuncionario), new { id = funcionario.Id }, funcionario);
            }
            catch
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                   "Erro ao tentar criar o funcionário");
            }
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult> Edit(int id, [FromBody] Funcionario funcionario)
        {
            try
            {
                if(funcionario.Id == id)
                {
                    await _funcionarioService.UpdateFuncionario(funcionario);
                            return Ok($"Funcionário com id {id} atualizado com sucesso");
                }
                else
                {
                    return BadRequest("Dados inválidos para atualização do funcionário");
                }
            }
            catch
            {
                return StatusCode(StatusCodes.Status204NoContent,
                   "Requst inválido");
            }
        }
        
        [HttpDelete("{id:int}")]
        public async Task<ActionResult> Delete(int id)
        {
            try
            {
                var funcionario = await _funcionarioService.GetFuncionario(id);
                if(funcionario != null)
                {
                    await _funcionarioService.DeleteFuncionario(funcionario);
                    return Ok($"Funcionário com id {id} deletado com sucesso");
                }
                else
                {
                    return NotFound($"Nenhum funcionário encontrado com o id {id}.");
                }
            }
            catch
            {
                return StatusCode(StatusCodes.Status204NoContent,
                   "Erro ao tentar deletar o funcionário");
            }
        }
    }
}
