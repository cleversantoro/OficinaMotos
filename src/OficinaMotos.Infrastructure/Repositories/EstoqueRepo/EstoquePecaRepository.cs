using Microsoft.EntityFrameworkCore;
using OficinaMotos.Domain.Entities;
using OficinaMotos.Domain.Interfaces.Repositories.EstoqueRepo;
using OficinaMotos.Infrastructure.Context;
using System.Threading.Tasks;

namespace OficinaMotos.Infrastructure.Repositories.EstoqueRepo
{
    public class EstoquePecaRepository : Repository<EstoquePeca>, IEstoquePecaRepository
    {
        public EstoquePecaRepository(OficinaContext context) : base(context)
        {
        }

        public override async Task<List<EstoquePeca>> GetAllAsync()
        {
            return await _dbSet
                .Include(o => o.Fabricante)
                .Include(o => o.Categoria)
                .Include(o => o.Localizacao)
                //.Include(o => o.Veiculo)
                //    .ThenInclude(v => v!.Modelo)
                //.Include(o => o.Anexos)
                //.Include(o => o.Avaliacoes)
                //.Include(o => o.Checklists)
                //.Include(o => o.Itens)
                //    .ThenInclude(i => i.Prestador)
                //.Include(o => o.Itens)
                //    .ThenInclude(i => i.AtividadeProfissional)
                //.Include(o => o.ListaObservacoes)
                //.Include(o => o.Historico)
                //.Include(o => o.Pagamentos)
                //.AsNoTracking()
                .AsSplitQuery()
                .ToListAsync();
        }

        public async Task<bool> ExistsByCodigoAsync(string codigo)
        {
            return await _dbSet.AnyAsync(p => p.Codigo == codigo);
        }
    }
}
