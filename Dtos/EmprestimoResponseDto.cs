using System.ComponentModel.DataAnnotations;

public class EmprestimoResponseDto
{
    public int Id { get; set; }
    public int ClienteId { get; set; }
    public int ContaId { get; set; }
    public decimal ValorSolicitado { get; set; }
    public decimal TaxaJurosMensal { get; set; }
    public int QuantidadeParcelas { get; set; }
    public string Status { get; set; } = "";
    public string? MotivoRecusa { get; set; }
    public DateTime DataSolicitacao { get; set; }
    public List<ParcelaResponseDto> Parcelas { get; set; } = new ();
    
}