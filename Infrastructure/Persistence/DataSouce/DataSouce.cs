using Core.Common.Enums;
using Core.DTOs;
using Core.Interfaces;

using Infrastructure.Persistence.DbContexts;
using Infrastructure.Persistence.DbEntities;

using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.DataSouce;
public class DataSouce(ChallengeDbContext _context) : IDataSource
{
    public ClienteDto? BuscarClientePorCpf(string cpf)
    {
        var clienteDto = _context.Clientes.FirstOrDefault(c => c.Cpf == cpf);
        return clienteDto is not null ? new ClienteDto
        {
            Id = clienteDto.Id,
            Nome = clienteDto.Nome,
            Email = clienteDto.Email,
            Cpf = clienteDto.Cpf
        } : null;
    }

    public ClienteDto? BuscarClientePorId(Guid id)
    {
        var cliente = _context.Clientes
            .FirstOrDefault(c => c.Id == id);
        return cliente is not null ? new ClienteDto
            {
            Id = cliente.Id,
            Nome = cliente.Nome,
            Email = cliente.Email,
            Cpf = cliente.Cpf
        } : null;
    }

    public PedidoDto? BuscarPedidoPorId(Guid id)
    {
        var pedido = _context.Pedidos
            .Include(p => p.Itens)
                .ThenInclude(i => i.Produto)
            .Include(p => p.Cliente)
            .FirstOrDefault(p => p.Id == id);

        return pedido is not null ? new PedidoDto
        {
            Id = pedido.Id,
            NumeroPedido = pedido.NumeroPedido,
            ClienteId = pedido.ClienteId,
            Cliente = pedido.Cliente is not null ? new ClienteDto
            {
                Id = pedido.Cliente.Id,
                Nome = pedido.Cliente.Nome,
                Email = pedido.Cliente.Email,
                Cpf = pedido.Cliente.Cpf
            } : null,
            Itens = pedido.Itens.Select(i => new ItemPedidoDto
            {
                ProdutoId = i.ProdutoId,
                PedidoId = i.PedidoId,
                Quantidade = i.Quantidade,
                Observacao = i.Observacao,
                Produto = i.Produto is not null ? new ProdutoDto
                {
                    Id = i.Produto.Id,
                    Nome = i.Produto.Nome,
                    Descricao = i.Produto.Descricao,
                    Preco = i.Produto.Preco,
                    Categoria = i.Produto.Categoria,
                    ImagemUrl = i.Produto.ImagemUrl
                } : null
            }).ToList(),
            Status = pedido.Status,
            DataCriacao = pedido.DataCriacao,
            DataUltimaAtualizacao = pedido.DataUltimaAtualizacao
        } : null;
    }

    public ProdutoDto? BuscarProdutoPorId(Guid id)
    {
        var produto = _context.Produtos
            .FirstOrDefault(p => p.Id == id);

        return produto is not null ? new ProdutoDto
        {
            Id = produto.Id,
            Nome = produto.Nome,
            Descricao = produto.Descricao,
            Preco = produto.Preco,
            Categoria = produto.Categoria,
            ImagemUrl = produto.ImagemUrl
        } : null;
    }

    public List<ProdutoDto> BuscarProdutosPorCategoria(int categoriaId)
    {
        var produtos = _context.Produtos
            .Where(p => ((int)p.Categoria) == categoriaId)
            .ToList();

        return produtos.Select(p => new ProdutoDto
        {
            Id = p.Id,
            Nome = p.Nome,
            Descricao = p.Descricao,
            Preco = p.Preco,
            Categoria = p.Categoria,
            ImagemUrl = p.ImagemUrl
        }).ToList();
    }

    public List<PedidoDto> BuscarTodosPedidos()
    {
        var pedidos = _context.Pedidos
            .Include(p => p.Itens)
                .ThenInclude(i => i.Produto)
            .Include(p => p.Cliente)
            .Where(p => p.Status == EStatusPedido.Pronto || p.Status == EStatusPedido.EmPreparacao || p.Status == EStatusPedido.Recebido)
            .ToList();

        var pedidosOrdenados = pedidos
            .OrderBy(p => p.Status == EStatusPedido.Pronto ? 0
                        : p.Status == EStatusPedido.EmPreparacao ? 1
                        : p.Status == EStatusPedido.Recebido ? 2
                        : 3) 
            .ThenBy(p => p.DataCriacao)
            .ToList();

        return pedidosOrdenados.Select(p => new PedidoDto
        {
            Id = p.Id,
            NumeroPedido = p.NumeroPedido,
            ClienteId = p.ClienteId,
            Cliente = p.Cliente is not null ? new ClienteDto
            {
                Id = p.Cliente.Id,
                Nome = p.Cliente.Nome,
                Email = p.Cliente.Email,
                Cpf = p.Cliente.Cpf
            } : null,
            Itens = p.Itens.Select(i => new ItemPedidoDto
            {
                ProdutoId = i.ProdutoId,
                PedidoId = i.PedidoId,
                Quantidade = i.Quantidade,
                Observacao = i.Observacao,
                Produto = i.Produto is not null ? new ProdutoDto
                {
                    Id = i.Produto.Id,
                    Nome = i.Produto.Nome,
                    Descricao = i.Produto.Descricao,
                    Preco = i.Produto.Preco,
                    Categoria = i.Produto.Categoria,
                    ImagemUrl = i.Produto.ImagemUrl
                } : null
            }).ToList(),
            Status = p.Status,
            DataCriacao = p.DataCriacao,
            DataUltimaAtualizacao = p.DataUltimaAtualizacao
        }).ToList();
    }

    public List<ProdutoDto> BuscarTodosProdutos()
    {
        var produtos = _context.Produtos
            .ToList();

        return produtos.Select(p => new ProdutoDto
        {
            Id = p.Id,
            Nome = p.Nome,
            Descricao = p.Descricao,
            Preco = p.Preco,
            Categoria = p.Categoria,
            ImagemUrl = p.ImagemUrl
        }).ToList();
    }

    public ClienteDto CadastrarCliente(string nome, string? email, string? cpf)
    {
        var cliente = new Cliente
        {
            Nome = nome,
            Email = email,
            Cpf = cpf
        };
        _context.Clientes.Add(cliente);

        _context.SaveChanges();
        return new ClienteDto
        {
            Id = cliente.Id,
            Nome = cliente.Nome,
            Email = cliente.Email,
            Cpf = cliente.Cpf
        };
    }

    public CobrancaDto CadastrarCobranca(Guid pedidoId, string qrCode)
    {
        var cobranca = new Cobranca
        {
            PedidoId = pedidoId,
            QrCode = qrCode,
            Status = EStatusPagamento.Pendente,
            DataPagamento = null
        };
        _context.Cobrancas.Add(cobranca);
        _context.SaveChanges();
        return new CobrancaDto
        {
            Id = cobranca.Id,
            PedidoId = cobranca.PedidoId,
            QrCode = cobranca.QrCode,
            Status = cobranca.Status,
            DataPagamento = cobranca.DataPagamento
        };
    }

    public PedidoDto CadastrarPedido(Guid clienteId, List<ItemPedidoDto> itens)
    {
        var pedido = new Pedido
        {
            ClienteId = clienteId,
            Itens = itens.Select(i => new ItemPedido
            {
                ProdutoId = i.ProdutoId,
                Quantidade = i.Quantidade,
                Observacao = i.Observacao,
            }).ToList(),
            Status = EStatusPedido.AguardandoPagamento,
            DataCriacao = DateTime.UtcNow,
            DataUltimaAtualizacao = DateTime.UtcNow
        };
        _context.Pedidos.Add(pedido);
        _context.SaveChanges();

        return new PedidoDto
        {
            Id = pedido.Id,
            NumeroPedido = pedido.NumeroPedido,
            ClienteId = pedido.ClienteId,
            Cliente = pedido.Cliente is not null ? new ClienteDto
            {
                Id = pedido.Cliente.Id,
                Nome = pedido?.Cliente.Nome,
                Email = pedido?.Cliente.Email,
                Cpf = pedido?.Cliente.Cpf
            } : null,
            Itens = pedido.Itens.Select(i => new ItemPedidoDto
            {
                ProdutoId = i.ProdutoId,
                PedidoId = i.PedidoId,
                Quantidade = i.Quantidade,
                Observacao = i.Observacao,
                Produto = new ProdutoDto
                {
                    Id = i.Produto.Id,
                    Nome = i.Produto.Nome,
                    Descricao = i.Produto.Descricao,
                    Preco = i.Produto.Preco,
                    Categoria = i.Produto.Categoria,
                    ImagemUrl = i.Produto.ImagemUrl
                }
            }).ToList(),
            Status = pedido.Status,
            DataCriacao = pedido.DataCriacao,
            DataUltimaAtualizacao = pedido.DataUltimaAtualizacao
        };
    }

    public ProdutoDto CadastrarProduto(string nome, string descricao, decimal preco, ECategoriaProduto Categoria, string imageUrl)
    {
        var produto = new Produto
        {
            Nome = nome,
            Descricao = descricao,
            Preco = preco,
            Categoria = Categoria,
            ImagemUrl = imageUrl
        };

        _context.Produtos.Add(produto);
        _context.SaveChanges();
        return new ProdutoDto
        {
            Id = produto.Id,
            Nome = produto.Nome,
            Descricao = produto.Descricao,
            Preco = produto.Preco,
            Categoria = produto.Categoria,
            ImagemUrl = produto.ImagemUrl
        };
    }

    public CobrancaDto? AtualizarStatusCobranca(Guid CobrancaId, EStatusPagamento status)
    {
        var cobranca = _context.Cobrancas
            .FirstOrDefault(c => c.Id == CobrancaId);
        cobranca.Status = status;
        cobranca.DataPagamento = DateTime.UtcNow;
        _context.SaveChanges();
        return cobranca is not null ? new CobrancaDto
        {
            Id = cobranca.Id,
            PedidoId = cobranca.PedidoId,
            QrCode = cobranca.QrCode,
            Status = cobranca.Status,
            DataPagamento = cobranca.DataPagamento
        } : null;
    }

    public ProdutoDto? EditarProduto(Guid id, string nome, string descricao, decimal preco, ECategoriaProduto Categoria, string imageUrl)
    {
        var produto = _context.Produtos
             .FirstOrDefault(p => p.Id == id);
        if (produto is null)
        {
            return null;
        }
        produto.Nome = nome;
        produto.Descricao = descricao;
        produto.Preco = preco;
        produto.Categoria = Categoria;
        produto.ImagemUrl = imageUrl;
        _context.SaveChanges();

        return new ProdutoDto
        {
            Id = produto.Id,
            Nome = produto.Nome,
            Descricao = produto.Descricao,
            Preco = produto.Preco,
            Categoria = produto.Categoria,
            ImagemUrl = produto.ImagemUrl
        };
    }

    public ProdutoDto? ExcluirProduto(Guid id)
    {
        var produto = _context.Produtos
            .FirstOrDefault(p => p.Id == id);

        if (produto is null)
        {
            return null;
        }
        _context.Produtos.Remove(produto);
        _context.SaveChanges();
        return new ProdutoDto
        {
            Id = produto.Id,
            Nome = produto.Nome,
            Descricao = produto.Descricao,
            Preco = produto.Preco,
            Categoria = produto.Categoria,
            ImagemUrl = produto.ImagemUrl
        };
    }

    public CobrancaDto? BuscarCobrancaPorId(Guid id)
    {
       var cobranca = _context.Cobrancas
            .FirstOrDefault(c => c.Id == id);
        return cobranca is not null ? new CobrancaDto
        {
            Id = cobranca.Id,
            PedidoId = cobranca.PedidoId,
            QrCode = cobranca.QrCode,
            Status = cobranca.Status,
            DataPagamento = cobranca.DataPagamento
        } : null;
    }

    public CobrancaDto? BuscarCobrancaPorPedidoId(Guid pedidoId)
    {
        var cobranca = _context.Cobrancas
            .FirstOrDefault(c => c.PedidoId == pedidoId);
        return cobranca is not null ? new CobrancaDto
        {
            Id = cobranca.Id,
            PedidoId = cobranca.PedidoId,
            QrCode = cobranca.QrCode,
            Status = cobranca.Status,
            DataPagamento = cobranca.DataPagamento
        } : null;
    }

    public PedidoDto? AtualizarStatusPedido(Guid id, EStatusPedido statusPedido)
    {
        var pedido = _context.Pedidos
            .FirstOrDefault(p => p.Id == id);

        if (pedido is null)
            {
            return null;
        }

        pedido.Status = statusPedido;
        pedido.DataUltimaAtualizacao = DateTime.UtcNow;
        _context.SaveChanges();
        return new PedidoDto
        {
            Id = pedido.Id,
            NumeroPedido = pedido.NumeroPedido,
            ClienteId = pedido.ClienteId,
            Cliente = pedido.Cliente is not null ? new ClienteDto
            {
                Id = pedido.Cliente.Id,
                Nome = pedido.Cliente.Nome,
                Email = pedido.Cliente.Email,
                Cpf = pedido.Cliente.Cpf
            } : null,
            Itens = pedido.Itens.Select(i => new ItemPedidoDto
            {
                ProdutoId = i.ProdutoId,
                PedidoId = i.PedidoId,
                Quantidade = i.Quantidade,
                Observacao = i.Observacao,
                Produto = i.Produto is not null ? new ProdutoDto
                {
                    Id = i.Produto.Id,
                    Nome = i.Produto.Nome,
                    Descricao = i.Produto.Descricao,
                    Preco = i.Produto.Preco,
                    Categoria = i.Produto.Categoria,
                    ImagemUrl = i.Produto.ImagemUrl
                } : null
            }).ToList(),
            Status = pedido.Status,
            DataCriacao = pedido.DataCriacao,
            DataUltimaAtualizacao = pedido.DataUltimaAtualizacao
        };
    }

    public CobrancaDto? ConfirmarPagamentoCobranca(Guid cobrancaId, DateTime dataPagamento)
    {
        var cobranca = _context.Cobrancas
            .FirstOrDefault(c => c.Id == cobrancaId);
        if (cobranca is null)
        {
            return null;
        }
        cobranca.DataPagamento = dataPagamento;
        cobranca.Status = EStatusPagamento.Aprovado;
        _context.SaveChanges();
        return new CobrancaDto
        {
            Id = cobranca.Id,
            PedidoId = cobranca.PedidoId,
            QrCode = cobranca.QrCode,
            Status = cobranca.Status,
            DataPagamento = cobranca.DataPagamento
        };
    }
}
