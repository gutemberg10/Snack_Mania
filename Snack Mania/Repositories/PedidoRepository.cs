using Snack_Mania.Context;
using Snack_Mania.Models;
using Snack_Mania.Repositories.Interfaces;

namespace Snack_Mania.Repositories
{ 
    public class PedidoRepository : IPedidoRepository
    {
        private readonly AppDbContext _appDbContext;
        private readonly CarrinhoCompra _carrinhoCompra;

        public PedidoRepository(AppDbContext appDbContext, CarrinhoCompra carrinhoCompra)
        {
            _appDbContext = appDbContext;
            _carrinhoCompra = carrinhoCompra;
        }

        public void CriarPedido(Pedido pedido)
        {
            pedido.PedidoEnviado = DateTime.Now;
            _appDbContext.pedidos.Add(pedido);
            _appDbContext.SaveChanges();

            var carrinhoCompraItens = _appDbContext.CarrinhoCompraItens;

            foreach(var carrinhoItem in carrinhoCompraItens)
            {
                PedidoDetalhe pedidoDetail = new PedidoDetalhe()
                {
                    Quantidade = carrinhoItem.Quantidade,
                    LancheId = carrinhoItem.Lanche.LancheId,
                    PedidoId = pedido.PedidoId,
                    Preco = carrinhoItem.Lanche.Preco
                };
                _appDbContext.pedidoDetalhes.Add(pedidoDetail);
            }
            _appDbContext.SaveChanges();
        }

       
    }
}
