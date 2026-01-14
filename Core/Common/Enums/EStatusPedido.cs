using System.ComponentModel.DataAnnotations;

namespace Core.Common.Enums
{
    public enum EStatusPedido {
        [Display(Name = "Recebido")]
        Recebido = 1,

        [Display(Name = "Em preparação")]
        EmPreparacao,

        [Display(Name = "Pronto")]
        Pronto,

        [Display(Name = "Finalizado")]
        Finalizado,
        
        [Display(Name = "Cancelado")]
        Cancelado,

        [Display(Name = "Aguardando Pagamento")]
        AguardandoPagamento,
    }
}
