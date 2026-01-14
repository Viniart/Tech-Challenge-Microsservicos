using Core.Common.Enums;
using Core.DTOs;

namespace Core.Interfaces;
public interface IDataSource
{
    ClienteDto CadastrarCliente(string nome, string? email, string? cpf);
    ClienteDto? BuscarClientePorCpf(string cpf);
    ClienteDto? BuscarClientePorId(Guid id);
    ProdutoDto CadastrarProduto(string nome, string descricao, decimal preco, ECategoriaProduto Categoria, string imageUrl);
    ProdutoDto? EditarProduto(Guid id, string nome, string descricao, decimal preco, ECategoriaProduto Categoria, string imageUrl);
    ProdutoDto? ExcluirProduto(Guid id);
    ProdutoDto? BuscarProdutoPorId(Guid id);
    List<ProdutoDto> BuscarTodosProdutos();
    List<ProdutoDto> BuscarProdutosPorCategoria(int categoriaId);
    PedidoDto CadastrarPedido(Guid clienteId, List<ItemPedidoDto> itens);
    PedidoDto? BuscarPedidoPorId(Guid id);
    List<PedidoDto> BuscarTodosPedidos();
    PedidoDto? AtualizarStatusPedido(Guid id, EStatusPedido statusPedido);
    CobrancaDto CadastrarCobranca(Guid pedidoId, string qrCode);
    CobrancaDto? AtualizarStatusCobranca(Guid CobrancaId, EStatusPagamento status);
    CobrancaDto? BuscarCobrancaPorId(Guid id);
    CobrancaDto? BuscarCobrancaPorPedidoId(Guid pedidoId);
    CobrancaDto? ConfirmarPagamentoCobranca(Guid cobrancaId, DateTime dataPagamento);
}
