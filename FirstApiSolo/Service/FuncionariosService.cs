using FirstApiSolo.Context;
using FirstApiSolo.DTO;
using FirstApiSolo.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FirstApiSolo.Service
{
    public class FuncionariosService : IFuncionarioService
    {
        private readonly AppDbContext _context;

        public FuncionariosService(AppDbContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<Funcionario>> GetFuncionarios()
        {
            return await _context.Funcionarios.ToListAsync();
        }
        public async Task<IEnumerable<Funcionario>> GetFuncionarioByNome(string nome)
        {
            IEnumerable<Funcionario> funcionarios;

            if (!string.IsNullOrWhiteSpace(nome))
            {
                funcionarios = await _context.Funcionarios.Where(n => n.Nome.Contains(nome)).ToListAsync();
            }
            else
            {
                funcionarios = await GetFuncionarios();
            }
            return funcionarios;

        }
        public async Task<IEnumerable<Funcionario>> GetFuncionarioByNome(FuncionarioQuery query)
        {
            IEnumerable<Funcionario> funcionarios;

            if (!string.IsNullOrWhiteSpace(query.Nome))
            {
                funcionarios = await _context.Funcionarios.Where(n => n.Nome.Contains(query.Nome)).ToListAsync();
            }
            else
            {
                funcionarios = await GetFuncionarios();
            }
            return funcionarios;
        }
        public async Task<Funcionario> GetFuncionario(int id)
        {
            var funcionario = await _context.Funcionarios.FindAsync(id);
            return funcionario;
        }
        public async Task CreateFuncionario(Funcionario funcionario)
        {
            _context.Funcionarios.Add(funcionario);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateFuncionario(Funcionario funcionario)
        {
            _context.Entry(funcionario).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        public async Task DeleteFuncionario(Funcionario funcionario)
        {
            _context.Funcionarios.Remove(funcionario);
            await _context.SaveChangesAsync();
        }
    }
}
