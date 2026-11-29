using Microsoft.EntityFrameworkCore;
using OficinaMotos.Domain.Entities;
using OficinaMotos.Domain.Interfaces.Repositories.OrdemServicoRepo;
using OficinaMotos.Infrastructure.Context;

namespace OficinaMotos.Infrastructure.Repositories.OrdemServicoRepo
{
    public class OrdemServicoItemRepository : Repository<OrdemServicoItem>, IOrdemServicoItemRepository
    {
        public OrdemServicoItemRepository(OficinaContext context) : base(context)
        {
        }

        public override async Task<List<OrdemServicoItem>> GetAllAsync()
        {
            return await _dbSet
                .Include(o => o.OrdemServico)
                .Include(o => o.Peca)
                .Include(o => o.AtividadeProfissional)
                .Include(o => o.Prestador)
                .AsNoTracking()
                .AsSplitQuery()
                .ToListAsync();
        }


    }
}
