using Core.Gateway;

using Domain.Entities;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.UseCase;
public class ClienteUseCases
{
    public static Cliente Cadastrar(string nome, string? email, string? cpf, ClienteGateway clienteGateway)
    {
        var cliente = new Cliente(Guid.NewGuid(), nome, email, cpf);
        var clienteCriado = clienteGateway.Cadastrar(nome, email, cpf);
        return clienteCriado;
    }

    public static Cliente BuscarPorCpf(string cpf, ClienteGateway clienteGateway)
    {
        var cliente = clienteGateway.BuscarPorCpf(cpf);
        return cliente;
    }

    public static Cliente BuscarPorId(Guid id, ClienteGateway clienteGateway)
    {
        var cliente = clienteGateway.BuscarPorId(id);
        return cliente;
    }
}
