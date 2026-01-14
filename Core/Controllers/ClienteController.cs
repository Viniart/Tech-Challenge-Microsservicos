using Core.Common.DefautResuts;
using Core.Common.Outputs.Restaurante;
using Core.Gateway;
using Core.Interfaces;
using Core.Presenters;
using Core.UseCase;
using Domain.Entities;

namespace Core.Controllers;
public class ClienteController(IDataSource _dataSource)
{
    public RetornoPadrao<ClienteResponse> Cadastrar(string nome, string? email, string? cpf)
    {
        var cliente = ClienteUseCases.Cadastrar(nome, email, cpf, new ClienteGateway(_dataSource));
        return ClientePresenter.ToResponse(cliente);
    }

    public RetornoPadrao<ClienteResponse> BuscarPorCpf(string cpf)
    {
        var cliente = ClienteUseCases.BuscarPorCpf(cpf, new ClienteGateway(_dataSource));
        return ClientePresenter.ToResponse(cliente);
    }
}
