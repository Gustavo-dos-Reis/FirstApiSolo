using FirstApiSolo.DTO;
using FirstApiSolo.Models;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace FirstApiSolo.Service
{
    public interface IFuncionarioService
    {
        Task<IEnumerable<Funcionario>> GetFuncionarios();
        Task<Funcionario> GetFuncionario(int id);
        Task<IEnumerable<Funcionario>> GetFuncionarioByNome(string nome);
        Task<IEnumerable<Funcionario>> GetFuncionarioByNome(FuncionarioQuery query);
        Task CreateFuncionario(Funcionario funcionario);
        Task UpdateFuncionario(Funcionario funcionario);

        Task DeleteFuncionario(Funcionario funcionario);

    }
}
