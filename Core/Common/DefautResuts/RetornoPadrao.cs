
using Domain.Entities;

namespace Core.Common.DefautResuts;

public class RetornoPadrao<T>
{
    public bool Sucesso { get; set; } = true;
    public string Mensagem { get; set; } = string.Empty;
    public T Dados { get; set; }

    public RetornoPadrao(T dados)
    {
        if (dados == null)
        {
            Sucesso = false;
            Mensagem = $"{typeof(T).Name} não encontrado.";
            Dados = default!;
        }
        else
        {
            Dados = dados;
        }
    }
}