using Core.Common.ValueObjects;

namespace Domain.Entities
{
    public class Cliente {
        public Guid Id { get; private set; }
        public string Cpf { get; private set; }
        public string? Nome { get; private set; }
        public string? Email { get; private set; }
        public DateTime DataCadastro { get; private set; } = DateTime.Now;

        public Cliente(Guid id,string? nome, string? email, string cpf)
        {
            Id = id;

            if (string.IsNullOrWhiteSpace(cpf))
                throw new ArgumentNullException(nameof(cpf), "CPF não pode ser vazio.");

            if (!CpfValidator.IsValid(cpf, out string cleanedCpf))
                throw new ArgumentException("CPF inválido.", nameof(cpf));

            Cpf = cleanedCpf;

            string? trimmedNome = nome?.Trim();
            if (trimmedNome is not null && trimmedNome.Length > 200)
                throw new ArgumentException("Nome não pode exceder 200 caracteres.", nameof(nome));
            Nome = string.IsNullOrWhiteSpace(trimmedNome) ? null : trimmedNome;

            string? trimmedEmail = email?.Trim();

            if (trimmedEmail is not null)
            {
                if (string.IsNullOrEmpty(trimmedEmail) && email != null) 
                    Email = null;
                
                else if (!string.IsNullOrEmpty(trimmedEmail))
                {
                    if (trimmedEmail.Length > 200)
                        throw new ArgumentException("Email não pode exceder 200 caracteres.", nameof(email));
                    if (!IsValidEmail(trimmedEmail))
                        throw new ArgumentException("Formato de email inválido.", nameof(email));
                    Email = trimmedEmail;
                }
                else
                    Email = null;
            }
            else
                Email = null;

            DataCadastro = DateTime.UtcNow;
        }

        private static bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email)) return true;
            try { return new System.Net.Mail.MailAddress(email).Address == email; }
            catch { return false; }
        }
    }
}
