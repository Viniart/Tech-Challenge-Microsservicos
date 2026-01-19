namespace Core.Common.ValueObjects
{
    public static class CpfValidator
    {
        public static bool IsValid(string? cpf, out string cleanedCpf)
        {
            cleanedCpf = string.Empty;
            if (string.IsNullOrWhiteSpace(cpf))
                return false;

            string trimmedCpfInput = cpf.Trim();

            var numeros = new string(trimmedCpfInput.Where(char.IsDigit).ToArray());
            cleanedCpf = numeros;

            if (numeros.Length != 11)
                return false;

            
            if (!numeros.All(char.IsDigit))
                return false;              
                                           
            var originalOnlyDigitsAndFormatting = new string(cpf.Where(c => char.IsDigit(c) || c == '.' || c == '-').ToArray());
            if (cpf.Any(c => !char.IsDigit(c) && c != '.' && c != '-' && !char.IsWhiteSpace(c)))
            {
                return false;
            }

            if (numeros.All(c => c == numeros[0]))
                return false;

            return true;
        }
    }
}