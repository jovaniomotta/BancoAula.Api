using System.ComponentModel.DataAnnotations;

public class SolicitarEmprestimoDto
{  
     [Required(ErrorMessage = "O campo ClienteId é obrigatório.")]
    public int ClienteId { get; set; }

    [Required(ErrorMessage = "O campo ContaId é obrigatório.")]
    public int ContaId { get; set; }

    [Range(100, 1000000, ErrorMessage = "O valor solicitado deve ser maior que zero.")]
    public decimal ValorSolicitado { get; set; }

    [Range(0.1, 100, ErrorMessage = "A taxa de juros mensal deve ser válida.")]
    public decimal TaxaJurosMensal { get; set; }

    [Range(1, 48, ErrorMessage = "A quantidade de parcelas deve ser entre 1 e 48.")]
    public int QuantidadeParcelas { get; set; }
}