using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Core.Common.Inputs
{
    /// <summary>
    /// Input para cadastro de cliente.
    /// Exemplo:
    /// {
    ///   "nome": "Cliente",
    ///   "email": "cliente@email.com",
    ///   "cpf": "04837917844"
    /// }
    /// </summary>
    public class CadastrarClienteInput
    {
        /// <summary>
        /// Nome completo do cliente.
        /// </summary>
        [Required]
        [DefaultValue("Cliente")]
        public string Nome { get; set; }

        /// <summary>
        /// Endereço de e-mail do cliente.
        /// </summary>
        [Required]
        [EmailAddress]
        [DefaultValue("cliente@email.com")]
        public string Email { get; set; }

        /// <summary>
        /// CPF do cliente (somente números).
        /// </summary>
        [Required]
        [DefaultValue("04837917844")]
        public string Cpf { get; set; }
    }
}
