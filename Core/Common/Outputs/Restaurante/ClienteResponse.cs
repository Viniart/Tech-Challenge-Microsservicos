using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Common.Outputs.Restaurante;
public class ClienteResponse
{
    public Guid Id { get; set; }
    public string Cpf { get; set; }
    public string? Nome { get; set; }
    public string? Email { get; set; }
    public DateTime DataCadastro { get; set; }
}
