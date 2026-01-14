
namespace Core.Common.DefautResuts;

public class RetornoListaPadrao<T>
{
    public bool Sucesso { get; set; } = true;
    public string Mensagem { get; set; } = string.Empty;
    public List<T> Dados { get; set; }

    public RetornoListaPadrao(List<T> dados)
    {
        Dados = dados;
    }
}