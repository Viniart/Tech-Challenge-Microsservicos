using Core.Interfaces;

using Domain.Entities;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Gateway;
public class ClienteGateway(IDataSource _dataSource)
{
    public Cliente Cadastrar(string nome, string? email, string? cpf)
    {
        var cliente = _dataSource.CadastrarCliente(nome, email,cpf);
        return new Cliente(cliente.Id, cliente.Nome, cliente.Email, cliente.Cpf);
    }

    public Cliente? BuscarPorCpf(string cpf)
    {
        var cliente = _dataSource.BuscarClientePorCpf(cpf);
        if (cliente is null) return null;
        return new Cliente(cliente.Id, cliente.Nome, cliente.Email, cliente.Cpf);
    }

    public Cliente? BuscarPorId(Guid id)
    {
        var cliente = _dataSource.BuscarClientePorId(id);
        if (cliente is null) return null;
        return new Cliente(cliente.Id, cliente.Nome, cliente.Email, cliente.Cpf);
    }
}
