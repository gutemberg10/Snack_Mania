using Microsoft.EntityFrameworkCore;
using Snack_Mania.Context;
using Snack_Mania.Models;
using Snack_Mania.Repositories.Interfaces;

namespace Snack_Mania.Repositories
{
    public class LancheRepository : ILancheRepository
    {
        private readonly AppDbContext _context;
        public LancheRepository(AppDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Lanche> Lanches => _context.Lanches.Include(c => c.Categoria);

        public IEnumerable<Lanche> lanchesPreferidos => _context.Lanches.Where(i => i.IsLanchePreferido).Include(c => c.Categoria);

        public Lanche GetLancheById(int lancheId)
        {
            return _context.Lanches.FirstOrDefault(i => i.LancheId == lancheId);
        }
    }
}
