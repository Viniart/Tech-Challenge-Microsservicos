using Core.Common.DefautResuts;
using Core.Common.Outputs.Restaurante;

using Domain.Entities;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Presenters;
public class ClientePresenter
{
    public static RetornoPadrao<ClienteResponse> ToResponse(Cliente cliente)
    {
        var clienteResponse = cliente != null ? new ClienteResponse
        {
            Id = cliente.Id,
            Cpf = cliente.Cpf,
            Nome = cliente.Nome,
            Email = cliente.Email,
            DataCadastro = cliente.DataCadastro
        } : null;
        return new RetornoPadrao<ClienteResponse>(clienteResponse);
    }

    public static RetornoListaPadrao<ClienteResponse> ToResponse(List<Cliente> cliente)
    {
        var clientesResponse = cliente.Select(c => new ClienteResponse
        {
            Id = c.Id,
            Cpf = c.Cpf,
            Nome = c.Nome,
            Email = c.Email,
            DataCadastro = c.DataCadastro
        }).ToList();
        return new RetornoListaPadrao<ClienteResponse>(clientesResponse);
    }
}
