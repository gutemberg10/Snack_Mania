using Microsoft.AspNetCore.Mvc;
using Snack_Mania.Repositories.Interfaces;

namespace Snack_Mania.Components
{
    public class CategoriaMenu : ViewComponent
    {
        private readonly ICategoriaRepository _categoriaRepository;

        public CategoriaMenu(ICategoriaRepository categoriaRepository)
        {
            _categoriaRepository = categoriaRepository;
        }

        public IViewComponentResult Invoke()
        {
            var categorias = _categoriaRepository.categorias.OrderBy(c => c.CategoriaNome);
            return View(categorias);
        }
    }
}
