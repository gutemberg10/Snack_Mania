using Snack_Mania.Context;
using Snack_Mania.Models;

namespace Snack_Mania.Areas.Admin.Servicos
{
    public class GraficoVendasService
    {
        private readonly AppDbContext _appDbContext;

        public GraficoVendasService(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }

        public List<LancheGrafico> GetVendasLanches(int dias = 360)
        {
            var data = DateTime.Now.AddDays(-dias);
            var lanches = (from pd in _appDbContext.pedidoDetalhes
                           join l in _appDbContext.Lanches on pd.LancheId equals l.LancheId
                           where pd.Pedido.PedidoEnviado >= data
                           group pd by new { pd.LancheId, l.Nome, }
                           into g
                           select new
                           {
                               LancheNome = g.Key.Nome,
                               LanchesQuantidade = g.Sum(q => q.Quantidade),
                               LanchesValorTotal = g.Sum(a => a.Preco * a.Quantidade)
                           });
            var lista = new List<LancheGrafico>();

            foreach(var item in lanches)
            {
                var lanche = new LancheGrafico();
                lanche.LancheNome = item.LancheNome;
                lanche.LancheQuantidade = item.LanchesQuantidade;
                lanche.LanchesValorTotal = item.LanchesValorTotal;
                lista.Add(lanche);

            }
            return lista;
        }
    }
}
