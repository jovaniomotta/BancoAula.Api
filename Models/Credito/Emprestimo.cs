namespace BancoAula.Api.Models.Credito;

public class Emprestimo
{
    public int Id { get; set; }
    
    public int ClienteId { get; set; }
    public Cliente? Cliente { get; set; }

    public int ContaId { get; set; }
    public Conta? Conta { get; set; }

    public decimal ValorSolicitado { get; set; }
    public decimal TaxaJurosMensal { get; set; }
    public int QuantidadeParcelas { get; set; }
    public string Status { get; set; } = "Aprovado";
    public string? MotivoRecusa { get; set; }
    public DateTime DataSolicitacao { get; set; }
    
    public List<Parcela> Parcelas { get; set; } = new();
   

}