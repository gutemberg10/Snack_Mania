using Snack_Mania.Context;
using Snack_Mania.Models;
using Snack_Mania.Repositories.Interfaces;

namespace Snack_Mania.Repositories
{
    public class CategoriaRepository : ICategoriaRepository
    {
        private readonly AppDbContext _context;

        public CategoriaRepository(AppDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Categoria> categorias => _context.Categorias;
    }

}
